using System.ComponentModel.DataAnnotations;

{
    
[Required]
[StringLength(100)]
public int Id { get; set; }

[EmailAddress]
[Required]
[StringLength(100)]
public int Id { get; set; }

[Phone]
[StringLength(150)]
public string Email { get; set; }

public string? Nome { get; set; }
public string? Telefone { get; set; }
public DateTime DataCadastro { get; set; }
public DateTime? DataAtualizacao { get; set; }

    }
}