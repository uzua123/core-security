namespace TsSecurity.Application.DTOs.Email
{
    public class EmailDto
    {
        public string FromName { get; set; } = string.Empty;
        public string From { get; set; } = string.Empty;
        public List<string> To { get; set; } = new List<string>();
        public List<string> Cc { get; set; } = new List<string>();
        public List<string> Bcc { get; set; } = new List<string>();
        public EmailMessageDto Message { get; set; } = new EmailMessageDto();
        public OptionsDto Options { get; set; } = new OptionsDto();
    }

    public class EmailMessageDto
    {
        public string Subject { get; set; } = string.Empty;
        public string Classification { get; set; } = string.Empty;
        public MailBodyDto Body { get; set; } = new MailBodyDto();
        public List<MailAttachmentDto> Attachment { get; set; } = new List<MailAttachmentDto>();
    }

    public class MailBodyDto
    {
        public string Value { get; set; } = string.Empty;
        public EnumBodyMail Format { get; set; } = EnumBodyMail.Text;
    }

    public enum EnumBodyMail
    {
        Text = 0,
        Flowed = 1,
        Html = 2,
        Enriched = 3,
        CompressedRichText = 4,
        RichText = 5
    }

    public class MailAttachmentDto
    {
        public string FileName { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Encode { get; set; } = "base64";
        public int Length { get; set; }

    }
    public class OptionsDto
    {
        public bool OpenTracking { get; set; }
        public bool ClickTracking { get; set; }
        public bool TextHtmlTracking { get; set; }
        public bool AutoTextBody { get; set; }
    }
}
