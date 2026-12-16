using System.Text;

namespace Tyuiu.MotorinDA.Sprint7.Project.V4.Lib;

internal static class CsvFile
{
    internal static List<string>? ReadRow(TextReader reader)
    {
        if (reader.Peek() == -1)
        {
            return null;
        }

        var fields = new List<string>();
        while (true)
        {
            var field = new StringBuilder();
            if (reader.Peek() == '"')
            {
                reader.Read();
                while (true)
                {
                    int character = reader.Read();
                    if (character == -1)
                    {
                        throw new InvalidDataException("Поле CSV содержит незакрытую кавычку.");
                    }

                    if (character == '"')
                    {
                        if (reader.Peek() != '"')
                        {
                            break;
                        }

                        reader.Read();
                    }

                    field.Append((char)character);
                }
            }
            else
            {
                while (reader.Peek() is not (-1 or ',' or '\r' or '\n' or '"'))
                {
                    field.Append((char)reader.Read());
                }
            }

            fields.Add(field.ToString());
            int delimiter = reader.Read();
            switch (delimiter)
            {
                case ',':
                    continue;
                case '\r':
                    if (reader.Peek() == '\n')
                    {
                        reader.Read();
                    }

                    return fields;
                case '\n':
                case -1:
                    return fields;
                default:
                    throw new InvalidDataException("Неверный разделитель полей CSV.");
            }
        }
    }

    internal static void Write(string path, string[] header, IEnumerable<string> records)
    {
        string destination = Path.GetFullPath(path);
        string temporaryPath = Path.Combine(Path.GetDirectoryName(destination)!, Path.GetRandomFileName());

        var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write);
        try
        {
            using (stream)
            using (var writer = new StreamWriter(stream, Encoding.UTF8))
            {
                writer.WriteLine(string.Join(",", header));
                foreach (string record in records)
                {
                    writer.WriteLine(record);
                }
            }

            File.Move(temporaryPath, destination, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    internal static string Quote(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";
}
