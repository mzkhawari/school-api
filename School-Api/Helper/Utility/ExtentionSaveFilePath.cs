using System.Drawing;


namespace SchoolApi.Utility;

public static class ExtentionSaveFilePath
{


    public static readonly string _mainFolder = PathConfig.DefaultContentPath;
    public static readonly string _thumbFolder = PathConfig.DefaultThumbPath;
    public static async Task<List<Tuple<string, string>>> ToSaveImagesAsync(this IFormFileCollection formCollection, string path) 
    {
        var filePath = "";
        var filePathThumb = "";
        var files = new List<Tuple<string, string>>();
             
            var Counter = 0;
            var date = DateTime.Now;
            var prefixName = "";
            IFormFile formFile;
            foreach (var f in formCollection)
            {
                try
                {
                    Counter++;
                    formFile = f;
                    prefixName = $"{date.Year}{date.Month}{date.Day}{date.Hour}{date.Minute}{date.Second}{date.Millisecond}";
                    try
                    {
                        filePath = Path.Combine(path, $"File_{prefixName}_{formFile.FileName}");
                        filePathThumb = Path.Combine(
                           path, _thumbFolder, $"File_thumb_{prefixName}_{formFile.FileName}");
                        //var dir = new DirectoryInfo(filePath);

                        using (var inputStream = new FileStream(filePath, FileMode.Create))
                        {
                            // read file to stream
                            await formFile.CopyToAsync(inputStream);
                            byte[] array = new byte[inputStream.Length];
                            inputStream.Seek(0, System.IO.SeekOrigin.Begin);
                            inputStream.Read(array, 0, array.Length);
                            string fName = formFile.FileName;
                        }

                        if ((formFile.FileName.ToLower().Contains("jpg")
                                || formFile.FileName.ToLower().Contains("jpeg")
                                || formFile.FileName.ToLower().Contains("png")
                                || formFile.FileName.ToLower().Contains("gif"))
                                && !formFile.FileName.ToLower().StartsWith("other"))
                        {
                            var image = Image.FromFile(filePath);
                            var newImage = image.ResizeImage(new Size(100, 125));
                            newImage.Save(filePathThumb);
                        }
                        else
                        {
                            filePathThumb = filePath;
                        }

                        filePathThumb = $"/content/{filePathThumb.Split("content")[1]}";
                        filePath = $"/content/{filePath.Split("content")[1]}";
                        //files.Add(Tuple.Create(filePath.Substring(filePath.IndexOf(_mainFolder)), filePathThumb.Substring(filePathThumb.IndexOf(_mainFolder))));
                        files.Add(Tuple.Create(filePath, filePathThumb.Substring(filePathThumb.IndexOf(_mainFolder))));
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

        return files;

    }

    public static async Task<Tuple<string, string>> ToSaveImageAsync(this IFormFileCollection formCollection, string path, bool isBase64=false)
    {
        var filePath = "";
        var filePathThumb = "";

        var filePathBase64 = "";
        var filePathThumbBase64 = "";

        var Counter = 0;
        var date = DateTime.Now;
        var prefixName = "";
        IFormFile formFile;
        IFormFile formFileThumb;
        foreach (var f in formCollection)
        {
            try
            {
                Counter++;
                formFile = f;
                formFileThumb = f;
                prefixName = $"{date.Year}{date.Month}{date.Day}{date.Hour}{date.Minute}{date.Second}{date.Millisecond}";
                try
                {
                    filePath = Path.Combine(path, $"File_{prefixName}_{formFile.FileName}");
                    filePathThumb = Path.Combine(
                       path, _thumbFolder, $"File_thumb_{prefixName}_{formFile.FileName}");
                    //var dir = new DirectoryInfo(filePath);

                    using (var inputStream = new FileStream(filePath, FileMode.Create))
                    {
                        // read file to stream
                        await formFile.CopyToAsync(inputStream);
                        byte[] array = new byte[inputStream.Length];
                        inputStream.Seek(0, System.IO.SeekOrigin.Begin);
                        inputStream.Read(array, 0, array.Length);
                        string fName = formFile.FileName;

                        filePathBase64 = Convert.ToBase64String(array);

                        Image image = Image.FromStream(inputStream, true, true);
                        var newImage = new Bitmap(100, 120);
                        using (var g = Graphics.FromImage(newImage))
                        {
                            g.DrawImage(image, 0, 0, 100, 120);
                        }
                        newImage.Save(filePathThumb);

                    }

                    if ((formFile.FileName.ToLower().Contains("jpg")
                            || formFile.FileName.ToLower().Contains("jpeg")
                            || formFile.FileName.ToLower().Contains("png")
                            || formFile.FileName.ToLower().Contains("gif"))
                            && !formFile.FileName.ToLower().StartsWith("other"))
                    {

                        //var image = Image.FromFile(filePathThumb);
                        //var newImage = image.ResizeImage(new Size(200, 250));
                        //newImage.Save(filePathThumb);

                        using (var inputStreamThumb = new FileStream(filePathThumb, FileMode.Open, FileAccess.Read))
                        {
                            
                            //await formFileThumb.CopyToAsync(inputStreamThumb);
                            byte[] arraythumb = new byte[inputStreamThumb.Length];
                            inputStreamThumb.Seek(0, System.IO.SeekOrigin.Begin);
                            inputStreamThumb.Read(arraythumb, 0, arraythumb.Length);
                            filePathThumbBase64 = Convert.ToBase64String(arraythumb);
                        }
                    }
                    else
                    {
                        filePathThumb = filePath;
                    }
                    filePathThumb = $"/content/{filePathThumb.Split("content")[1]}";
                    filePath = $"/content/{filePath.Split("content")[1]}";                    
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        if (isBase64)
        {
            return Tuple.Create(filePathBase64, filePathThumbBase64);
        }
        else
        {
            return Tuple.Create(filePath.Substring(filePath.IndexOf(_mainFolder)), filePathThumb.Substring(filePath.IndexOf(_mainFolder)));
        }


    }

    public static async Task<Tuple<string, string>> ToSaveImageAsync(this IFormFile formFile, string path)
    {
        var filePath = "";
        var filePathThumb = "";
         
        var Counter = 0;
        var date = DateTime.Now;
        var prefixName = "";
        try
            {
                Counter++;
                prefixName = $"{date.Year}{date.Month}{date.Day}{date.Hour}{date.Minute}{date.Second}{date.Millisecond}";
                try
                {
                    filePath = Path.Combine(path, $"File_{prefixName}_{formFile.FileName}");
                    filePathThumb = Path.Combine(
                       path, _thumbFolder, $"File_thumb_{prefixName}_{formFile.FileName}");
                    //var dir = new DirectoryInfo(filePath);

                    using (var inputStream = new FileStream(filePath, FileMode.Create, FileAccess.ReadWrite))
                    {
                        // read file to stream
                        await formFile.CopyToAsync(inputStream);
                        byte[] array = new byte[inputStream.Length];
                        inputStream.Seek(0, System.IO.SeekOrigin.Begin);
                        inputStream.Read(array, 0, array.Length);
                        string fName = formFile.FileName;
                    }

                    if ((formFile.FileName.ToLower().Contains("jpg")
                            || formFile.FileName.ToLower().Contains("jpeg")
                            || formFile.FileName.ToLower().Contains("png")
                            || formFile.FileName.ToLower().Contains("gif"))
                            && !formFile.FileName.ToLower().StartsWith("other"))
                    {
                        var image = Image.FromFile(filePath);
                        image.ResizeImage(new Size(100, 120));
                        image.Save(filePathThumb);
                    }
                    else
                    {
                        filePathThumb = filePath;
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        return Tuple.Create(filePath.Substring(filePath.IndexOf(_mainFolder)), filePathThumb.Substring(filePath.IndexOf(_mainFolder)));
        //filePathThumb = $"/content/{filePathThumb.Split("content")[1]}";
        //filePath = $" {filePath.Split("assets")[1]}";                    
        //return Tuple.Create(filePath, filePathThumb);
    }

    public static async Task<List<string>> ToSaveFilesAsync(this IFormFileCollection formCollection, string path)
    {
        var filePath = "";
        var files = new List<string>();
         
        var Counter = 0;
        var date = DateTime.Now;
        var prefixName = "";
        IFormFile formFile;
        foreach (var f in formCollection)
        {
            try
            {
                Counter++;
                formFile = f;
                prefixName = $"{date.Year}{date.Month}{date.Day}{date.Hour}{date.Minute}{date.Second}{date.Millisecond}";
                try
                {
                    filePath = Path.Combine(path, $"File_{prefixName}_{formFile.FileName}");

                    using (var inputStream = new FileStream(filePath, FileMode.Create, FileAccess.ReadWrite))
                    {
                        // read file to stream
                        await formFile.CopyToAsync(inputStream);
                        byte[] array = new byte[inputStream.Length];
                        inputStream.Seek(0, System.IO.SeekOrigin.Begin);
                        inputStream.Read(array, 0, array.Length);
                        string fName = formFile.FileName;
                        files.Add(filePath.Substring(filePath.IndexOf(_mainFolder)));
                    }                    
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        return files;
    }

    public static async Task<string> ToSaveFileAsync(this IFormFile formFile, string path)
    {
        var filePath = "";
        
        var Counter = 0;
        var date = DateTime.Now;
        var prefixName = "";
            try
            {
                Counter++;
                prefixName = $"{date.Year}{date.Month}{date.Day}{date.Hour}{date.Minute}{date.Second}{date.Millisecond}";
                try
                {
                    filePath = Path.Combine(path, $"File_{prefixName}_{formFile.FileName}");

                    using (var inputStream = new FileStream(filePath, FileMode.Create, FileAccess.ReadWrite))
                    {
                        // read file to stream
                        await formFile.CopyToAsync(inputStream);
                        byte[] array = new byte[inputStream.Length];
                        inputStream.Seek(0, System.IO.SeekOrigin.Begin);
                        inputStream.Read(array, 0, array.Length);
                        string fName = formFile.FileName;
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        return filePath.Substring(filePath.IndexOf(_mainFolder));
    }


    public static string ToSaveBase64(this string formFile)
    {

        byte[] bytes = File.ReadAllBytes(formFile);
        string file = Convert.ToBase64String(bytes);
        return file;
    }

    public static Image LoadImageFromBase64(this string base64, string path)
    {
        //data:image/gif;base64,
        //this image is a single pixel (black)
        byte[] bytes = Convert.FromBase64String(base64);

        Image image;
        using (MemoryStream ms = new MemoryStream(bytes))
        {
            image = Image.FromStream(ms);
        }

        return image;
    }

}



