namespace TyrAds.Internal.Infrastructure.JsonSerializer
{
    internal interface IJsonConverter
    {
        object Deserialize(object root);
    }

    internal interface IJsonConverter<T> : IJsonConverter
    {
        new T Deserialize(object root);
    }
}
