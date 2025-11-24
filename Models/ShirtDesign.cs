namespace TestEDp.Models
{
    public class ShirtDesign
    {
        public int Id { get; set; }
        public string DesignName { get; set; } = string.Empty;
        public string BaseColor { get; set; } = "#FFFFFF";

        // REMOVED: public string TextureImage...

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // NEW: A list to hold multiple stickers
        public List<DesignLayer> Layers { get; set; } = new List<DesignLayer>();
    }
}