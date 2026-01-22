using System.Text;

namespace LLMPlayground.Sandbox
{
    internal class RevisoreResponseDTO
    {
        public bool reviewOk { get; set; }
        public string? reason { get; set; }
        public string message { get; set; } = string.Empty;
        public string[] hints { get; set; } = Array.Empty<string>();

        public override string ToString()
        {
            var ret = new StringBuilder($"reviewOk: {reviewOk}\nreason: {reason}\nmessage: {message}");

            if (hints.Length > 0)
            {
                ret.AppendLine("\nhints:");
                foreach (var hint in hints)
                {
                    ret.AppendLine($"- {hint}");
                }
            }

            return ret.ToString();
        } 
    }
}
