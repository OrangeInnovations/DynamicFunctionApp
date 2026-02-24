namespace DynamicFunctionApp.Services
{
    using DynamicFunctionApp.Models;
    public interface IMetaService
    {
        MetaData GetMetaDataByPath(string path, string verb);
    }
}
