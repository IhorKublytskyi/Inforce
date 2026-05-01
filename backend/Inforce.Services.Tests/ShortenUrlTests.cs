using System.Threading;
using System.Threading.Tasks;
using Inforce.DataProvider.Entities;
using Inforce.Services.ShortenUrls;
using Inforce.Services.ShortenUrls.Abstraction;
using Inforce.Services.ShortenUrls.Exceptions;
using NSubstitute;

namespace Inforce.Services.Tests;

public class ShortenUrlServiceTests
{
    private readonly IUrlCache _cache;
    private readonly IShortenUrlRepository _repository;
    private readonly ShortenUrlService _service;

    public ShortenUrlServiceTests()
    {
        _cache = Substitute.For<IUrlCache>();
        _repository = Substitute.For<IShortenUrlRepository>();
        _service = new ShortenUrlService(_cache, _repository);
    }

    [Fact(DisplayName = "ShortenUrlAsync should throw DuplicateException if URL already exists in cache")]
    public async Task ShortenUrlAsync_ShouldThrowDuplicateException_WhenUrlIsInCache()
    {
        // Arrange
        var longUrl = "https://google.com";
        _cache.TryGetShortenUrlAsync(longUrl, Arg.Any<CancellationToken>())
              .Returns(ValueTask.FromResult<string?>("existing_token"));

        // Act & Assert
        await Assert.ThrowsAsync<DuplicateException>(() => 
            _service.ShortenUrlAsync(longUrl, 1, CancellationToken.None).AsTask());
    }

    [Fact(DisplayName = "ShortenUrlAsync should throw DuplicateException if URL already exists in repository")]
    public async Task ShortenUrlAsync_ShouldThrowDuplicateException_WhenUrlIsInRepository()
    {
        // Arrange
        var longUrl = "https://github.com/IhorKublytskyi";
        _cache.TryGetShortenUrlAsync(longUrl, Arg.Any<CancellationToken>())
              .Returns(ValueTask.FromResult<string?>(null));
        
        _repository.GetByLongUrlAsync(longUrl, Arg.Any<CancellationToken>())
                   .Returns(ValueTask.FromResult<ShortenUrl?>(new ShortenUrl { CreatedById = 1, LongUrl = longUrl }));

        // Act & Assert
        await Assert.ThrowsAsync<DuplicateException>(() => 
            _service.ShortenUrlAsync(longUrl, 1, CancellationToken.None).AsTask());
    }

	[Fact(DisplayName = "ShortenUrlAsync should create new URL when it does not exist")]
	public async Task ShortenUrlAsync_ShouldCreateNewUrl_WhenItDoesNotExist()
	{
		// Arrange
		var longUrl = "https://newurl.com";
		var userId = 1;
		var expectedToken = "testToken123"; 

		_cache.TryGetShortenUrlAsync(longUrl, Arg.Any<CancellationToken>())
			.Returns(ValueTask.FromResult<string?>(null));
		_repository.GetByLongUrlAsync(longUrl, Arg.Any<CancellationToken>())
			.Returns(ValueTask.FromResult<ShortenUrl?>(null));

		_repository.When(x => x.CreateAsync(Arg.Any<ShortenUrl>(), Arg.Any<CancellationToken>()))
			.Do(callInfo => 
			{
				var entity = callInfo.Arg<ShortenUrl>();
				entity.Token = expectedToken; 
			});

		// Act
		var result = await _service.ShortenUrlAsync(longUrl, userId, CancellationToken.None);

		// Assert
		Assert.NotNull(result);
		Assert.Equal(expectedToken, result); 
    
		await _repository.Received(1).CreateAsync(Arg.Is<ShortenUrl>(u => u.LongUrl == longUrl && u.CreatedById == userId), Arg.Any<CancellationToken>());
		await _cache.Received(1).SetPairAsync(longUrl, expectedToken, Arg.Any<CancellationToken>());
}

	[Fact(DisplayName = "GetLongUrlByTokenAsync should return URL from cache if available")]
	public async Task GetLongUrlByTokenAsync_ShouldReturnFromCache_IfAvailable()
	{
		// Arrange
		var token = "abc12345";
		var expectedUrl = "https://google.com";

		_cache.TryGetLongUrlAsync(token, Arg.Any<CancellationToken>())
			.Returns(ValueTask.FromResult<string?>(expectedUrl));

		// Act
		var result = await _service.GetLongUrlByTokenAsync(token, CancellationToken.None);

		// Assert
		Assert.Equal(expectedUrl, result);
		await _repository.DidNotReceive().GetByTokenAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
	}

    [Fact(DisplayName = "GetLongUrlByTokenAsync should go to repository if cache is empty")]
    public async Task GetLongUrlByTokenAsync_ShouldGoToRepository_WhenCacheIsEmpty()
    {
        // Arrange
        var token = "token123";
        var expectedUrl = "https://domain.com";
        _cache.TryGetLongUrlAsync(token, Arg.Any<CancellationToken>())
              .Returns(ValueTask.FromResult<string?>(null));
        
        _repository.GetByTokenAsync(token, Arg.Any<CancellationToken>())
                   .Returns(ValueTask.FromResult<ShortenUrl?>(new ShortenUrl { CreatedById = 1, LongUrl = expectedUrl, Token = token }));

        // Act
        var result = await _service.GetLongUrlByTokenAsync(token, CancellationToken.None);

        // Assert
        Assert.Equal(expectedUrl, result);
        await _repository.Received(1).GetByTokenAsync(token, Arg.Any<CancellationToken>());
        await _cache.Received(1).SetPairAsync(expectedUrl, token, Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "GetLongUrlByTokenAsync should throw NotFoundException if token does not exist in cache and repository")]
    public async Task GetLongUrlByTokenAsync_ShouldThrowNotFoundException_WhenTokenDoesNotExist()
    {
        // Arrange
        var token = "invalid";
        _cache.TryGetLongUrlAsync(token, Arg.Any<CancellationToken>())
              .Returns(ValueTask.FromResult<string?>(null));
        _repository.GetByTokenAsync(token, Arg.Any<CancellationToken>())
                   .Returns(ValueTask.FromResult<ShortenUrl?>(null));

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => 
            _service.GetLongUrlByTokenAsync(token, CancellationToken.None).AsTask());
    }
}