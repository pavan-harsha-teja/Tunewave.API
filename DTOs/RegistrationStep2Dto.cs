namespace Tunewave.API.DTOs
{
    public class RegistrationStep2Dto
    {
        /*public int RegistrationId { get; set; }
        public int InviteRequestId { get; set; }


        public string ApplyingFor { get; set; } = null!;
        public string ArtistType { get; set; } = null!;
        public string ArtistBandPublicName { get; set; } = null!;*/

        public int InviteRequestId { get; set; }

        // Artist | Label | Youtube
        public string ApplyingFor { get; set; }

        // 🎨 Artist fields
        public string? ArtistType { get; set; }
        public string? ArtistBandPublicName { get; set; }

        // 🏷️ Label fields
        public string? LabelName { get; set; }
        public string? LabelRepresentativeName { get; set; }

        // ▶️ YouTube fields
        public string? ChannelName { get; set; }
        public string? ChannelURL { get; set; }
        public string? EmailIDLinkedwithchannel { get; set; }
    }
}
