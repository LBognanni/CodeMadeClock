namespace CodeMade.ClockLib.SkinPacks;

interface IFileWriter
{
    void Import(string fileOrDirectoryName);
    void Write(string fileName, string contents);
    void ReplacePack(string oldPack, string newPack);
}