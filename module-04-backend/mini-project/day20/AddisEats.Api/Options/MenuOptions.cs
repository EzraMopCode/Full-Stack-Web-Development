using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Options;

public class MenuOptions
{
    [Range(1, 100)] public int DefaultPageSize { get; set; }
}
