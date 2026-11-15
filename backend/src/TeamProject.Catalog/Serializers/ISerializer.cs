namespace TeamProject.Catalog.Serializers
{
    internal interface ISerializer<T>
    {
        public string Serialize(T query);
    }
}
