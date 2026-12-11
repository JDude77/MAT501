using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;

public static class OutputFile
{
    private static readonly string _timestamp = System.DateTime.Now.ToString();

    public static void WriteToBinaryFile<T>(string filePath, T writeObject)
    {
        filePath += "_" + _timestamp;
        using Stream stream = File.Open(filePath, FileMode.Create);
        BinaryFormatter formatter = new();
        formatter.Serialize(stream, writeObject);
    }

    public static T ReadFromBinaryFile<T>(string filePath)
    {
        filePath += "_" + _timestamp;
        using Stream stream = File.Open(filePath, FileMode.Open);
        BinaryFormatter formatter = new();
        return (T)formatter.Deserialize(stream);
    }
}