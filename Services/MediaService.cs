namespace SampleAppV2;

public class MediaService
{
    public async Task<string?> PickAndSaveImageAsync()
    {
        FileResult? result = await MediaPicker.Default.PickPhotoAsync();

        if (result == null)
            return null;

        string extension = Path.GetExtension(result.FileName);
        string fileName = $"{Guid.NewGuid()}{extension}";
        string localPath = Path.Combine(FileSystem.AppDataDirectory, fileName);

        await using var sourceStream = await result.OpenReadAsync();
        await using var localStream = File.OpenWrite(localPath);
        await sourceStream.CopyToAsync(localStream);

        return localPath;
    }
}