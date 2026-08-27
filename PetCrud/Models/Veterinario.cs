using System.ComponentModel.DataAnnotations;

namespace PetCrud.Models
{
    public class Veterinario
    {
        [Key]
        public int IdVeterinario { get; set; }
        public string Nome { get; set; }
        public string CRMV { get; set; }
        public string Especialidade { get; set; }
        public string Telefone { get; set; }
        public char sexo { get; set; }

    }
}
