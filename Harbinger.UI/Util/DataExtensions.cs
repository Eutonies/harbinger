using Harbinger.Domain.Util;

using Microsoft.AspNetCore.Components.Forms;

namespace Harbinger.UI.Util;

public static class DataExtensions
{

    public static byte[] ReadBytes(this IBrowserFile fil)
    {
        using var stream = fil.OpenReadStream();
        var returnee = stream.ToByteArray();
        return returnee;
    }

    public static async Task<byte[]> ReadBytesAsync(this IBrowserFile fil)
    {
        using var stream = fil.OpenReadStream();
        var returnee = await stream.ToByteArrayAsync();
        return returnee;
    }

    public static async Task<IReadOnlyCollection<(string FileName, byte[] Data)>> ReadAll(this IEnumerable<IBrowserFile> files)
    {
        if (files.Empty())
            return [];
        var namesAndTasks = files
            .Select(_ => (Nam: _.Name, DataTask: _.ReadBytesAsync()))
            .ToReadOnly();
        await Task.WhenAll(namesAndTasks.Select(_ => _.DataTask));
        var returnee = namesAndTasks
            .Select(_ => (FileName: _.Nam, Data: _.DataTask.Result))
            .ToArray();
        return returnee;
    }

    public static byte[] ToByteArray(this Stream stream)
    {
        var returnee = new byte[0];
        using (var ms = new MemoryStream())
        {
            stream.CopyTo(ms);
            returnee = ms.ToArray();
        }
        return returnee;
    }

    public static async Task<byte[]> ToByteArrayAsync(this Stream stream)
    {
        var returnee = new byte[0];
        using (var ms = new MemoryStream())
        {
            await stream.CopyToAsync(ms);
            returnee = ms.ToArray();
        }
        return returnee;
    }


}
