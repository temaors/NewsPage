using System.ComponentModel.DataAnnotations;

namespace PRAS.Web.Models;

public class News
{
    public int Id { get; set; }

    [Required(ErrorMessageResourceType = typeof(PRAS.Web.Resources.SharedResource), ErrorMessageResourceName = "Validation_TitleRequired")]
    [StringLength(200, ErrorMessageResourceType = typeof(PRAS.Web.Resources.SharedResource), ErrorMessageResourceName = "Validation_TitleMaxLength")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Display_Image", ResourceType = typeof(PRAS.Web.Resources.SharedResource))]
    public string? ImagePath { get; set; }

    [Required(ErrorMessageResourceType = typeof(PRAS.Web.Resources.SharedResource), ErrorMessageResourceName = "Validation_SubtitleRequired")]
    [StringLength(300, ErrorMessageResourceType = typeof(PRAS.Web.Resources.SharedResource), ErrorMessageResourceName = "Validation_SubtitleMaxLength")]
    public string Subtitle { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(PRAS.Web.Resources.SharedResource), ErrorMessageResourceName = "Validation_BodyRequired")]
    public string Body { get; set; } = string.Empty;

    [DataType(DataType.DateTime)]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}


