namespace Gym.Presentaion.Models;

// Member photos are kept in wwwroot/uploads/members.
public class PhotoStorage(IWebHostEnvironment env)
{
    private const long MaxBytes = 2 * 1024 * 1024;
    private const string Folder = "/uploads/members/";

    public async Task<(string? Path, string? Error)> SaveAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0) return (null, null);
        if (file.Length > MaxBytes) return (null, "The photo must be 2 MB or less.");

        // The type comes from the file content, never from its name.
        var head = new byte[12];
        await using var input = file.OpenReadStream();
        var read = await input.ReadAtLeastAsync(head, head.Length, throwOnEndOfStream: false);
        var ext = read < 12 ? null
            : head[0] == 0xFF && head[1] == 0xD8 && head[2] == 0xFF ? ".jpg"
            : head.AsSpan(0, 4).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47 }) ? ".png"
            : head.AsSpan(0, 4).SequenceEqual("RIFF"u8) && head.AsSpan(8, 4).SequenceEqual("WEBP"u8) ? ".webp"
            : null;
        if (ext is null) return (null, "Choose a JPG, PNG or WEBP image.");

        var name = Guid.NewGuid().ToString("N") + ext;
        var dir = System.IO.Path.Combine(env.WebRootPath, "uploads", "members");
        Directory.CreateDirectory(dir);
        input.Position = 0;
        await using var output = File.Create(System.IO.Path.Combine(dir, name));
        await input.CopyToAsync(output);
        return (Folder + name, null);
    }

    public void Delete(string? path)
    {
        if (path is null || !path.StartsWith(Folder)) return;
        var full = System.IO.Path.Combine(env.WebRootPath, "uploads", "members", System.IO.Path.GetFileName(path));
        if (File.Exists(full)) File.Delete(full);
    }
}
