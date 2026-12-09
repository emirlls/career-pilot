using System.IO;

namespace CareerPilot.Models.ProfilePhotos;

public sealed record ProfilePhotoFile(Stream Content, string ContentType);
