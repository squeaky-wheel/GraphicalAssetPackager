namespace GraphicalAssetPackager.Auxiliary
{
    public class EndiannessInspector : IEndiannessInspector
    {
        public bool IsLittleEndian() => BitConverter.IsLittleEndian;
    }
}
