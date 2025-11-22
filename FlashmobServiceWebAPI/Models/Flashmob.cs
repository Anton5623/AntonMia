using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using FlashmobServiceWebAPI.Models.Enums;

namespace FlashmobServiceWebAPI.Models
{
    public class Flashmob
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string OrganizerId { get; set; } = string.Empty;

        [BsonRepresentation(BsonType.ObjectId)]
        public string CategoryId { get; set; } = string.Empty;

        [BsonRepresentation(BsonType.Int32)]
        public FlashmobStatus Status { get; set; } = FlashmobStatus.Planning;

        public int ExpectedParticipants { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}