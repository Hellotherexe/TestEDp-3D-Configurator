using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TestEDp.Models
{
    [Table("DesignLayers")]
    public class DesignLayer
    {
        public int Id { get; set; }

        public string ImageData { get; set; } = string.Empty;

        // New Property!
        public string Zone { get; set; } = "front";

        public float PosX { get; set; }
        public float PosY { get; set; }
        public float Scale { get; set; }

        public int ShirtDesignId { get; set; }

        [JsonIgnore]
        public ShirtDesign? ShirtDesign { get; set; }
    }
}