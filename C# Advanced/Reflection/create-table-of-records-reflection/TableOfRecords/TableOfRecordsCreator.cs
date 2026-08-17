using System.Globalization;
using System.Reflection;
using System.Text;

namespace TableOfRecords;

/// <summary>
/// Presents method that write in table form to the text stream a set of elements of type T.
/// </summary>
public static class TableOfRecordsCreator
{
    private const char BorderCorner = '+';
    private const char BorderHorizontal = '-';
    private const char BorderVertical = '|';
    private const int ColumnPadding = 1;
    private const char Space = ' ';

    /// <summary>
    /// Write in table form to the text stream a set of elements of type T (<see cref="ICollection{T}"/>),
    /// where the state of each object of type T is described by public properties that have only build-in
    /// type (int, char, string etc.)
    /// </summary>
    /// <typeparam name="T">Type selector.</typeparam>
    /// <param name="collection">Collection of elements of type T.</param>
    /// <param name="writer">Text stream.</param>
    /// <exception cref="ArgumentNullException">Throw if <paramref name="collection"/> is null.</exception>
    /// <exception cref="ArgumentNullException">Throw if <paramref name="writer"/> is null.</exception>
    /// <exception cref="ArgumentException">Throw if <paramref name="collection"/> is empty.</exception>
    public static void WriteTable<T>(ICollection<T>? collection, TextWriter? writer)
    {
        ArgumentNullException.ThrowIfNull(collection);
        ArgumentNullException.ThrowIfNull(writer);
        if (collection.Count == 0)
        {
            throw new ArgumentException(null, nameof(collection));
        }

        PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
        int[] widths = new int[properties.Length];

        void WriteBorder()
        {
            writer.Write(BorderCorner);

            foreach (int width in widths)
            {
                writer.Write(new string(BorderHorizontal, width + (ColumnPadding * 2)));
                writer.Write(BorderCorner);
            }

            writer.WriteLine();
        }

        void WriteRow(T item)
        {
            var row = new StringBuilder();
            _ = row.Append(BorderVertical);

            for (int i = 0; i < properties.Length; i++)
            {
                object? value = properties[i].GetValue(item);

                string text = GetFormattedValue(value);
                bool isLeftAligned = IsLeftAligned(properties[i].PropertyType);

                _ = row.Append(Space);
                _ = row.Append(isLeftAligned ? text.PadRight(widths[i]) : text.PadLeft(widths[i]));
                _ = row.Append(Space);
                _ = row.Append(BorderVertical);
            }

            writer.WriteLine(row);
        }

        void WriteHeader()
        {
            var header = new StringBuilder();
            _ = header.Append(BorderVertical);

            for (int i = 0; i < properties.Length; i++)
            {
                _ = header.Append(Space);
                _ = header.Append(properties[i].Name.PadRight(widths[i]));
                _ = header.Append(Space);
                _ = header.Append(BorderVertical);
            }

            writer.WriteLine(header);
        }

        for (int i = 0; i < properties.Length; i++)
        {
            widths[i] = properties[i].Name.Length;

            foreach (T item in collection)
            {
                string value = properties[i].GetValue(item)?.ToString() ?? string.Empty;
                widths[i] = Math.Max(widths[i], value.Length);
            }
        }

        WriteBorder();
        WriteHeader();
        WriteBorder();

        foreach (T item in collection)
        {
            WriteRow(item);
            WriteBorder();
        }

        writer.Flush();
    }

    private static string GetFormattedValue(object? value)
    {
        return value switch
        {
            null => string.Empty,
            IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString() ?? string.Empty,
        };
    }

    private static bool IsLeftAligned(Type type)
    {
        Type underlyingType = Nullable.GetUnderlyingType(type) ?? type;
        return underlyingType == typeof(string) || underlyingType == typeof(char);
    }
}
