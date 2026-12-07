using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.Domain.Fonts;

public interface IHarbingerFontProvider
{

    Task<IReadOnlyCollection<HarFont>> LoadAll();
}

public abstract record HarbingerFontProviderBase : IHarbingerFontProvider
{
    private readonly TaskCompletionSource<IReadOnlyCollection<HarFont>> _initLoadSource = new TaskCompletionSource<IReadOnlyCollection<HarbingerFont>>();
    private readonly SemaphoreSlim _initLock = new SemaphoreSlim(1, 1);
    private Option<Task> _initLoad = Option.None<Task>();

    private Option<IReadOnlyCollection<HarFont>> CachedFonts => _initLoadSource.Task
        .Pipe(Option.Some)
        .Where(_ => _.IsCompletedSuccessfully)
        .Map(_ => _.Result);

    public async Task<IReadOnlyCollection<HarFont>> LoadAll()
    {
        var cachedOpt = CachedFonts;
        foreach (var cac in cachedOpt)
            return cac;
        await _initLock.WaitAsync();
        try
        {
            if (_initLoad.IsNone)
                _initLoad = Option.Some(Task.Run(async () =>
                {
                    try
                    {
                        var loaded = await DoActualLoad();
                        if (loaded.Any())
                            _initLoadSource.SetResult(loaded);
                    }
                    finally
                    {
                        _initLoad = Option.None<Task>();
                    }
                }));
        }
        finally
        {
            _initLock.Release();
        }
        var returnee = await _initLoadSource.Task;
        return returnee;

    }

    protected abstract Task<IReadOnlyCollection<HarFont>> DoActualLoad();

}
