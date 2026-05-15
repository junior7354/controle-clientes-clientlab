namespace ControleClientesClientLab.Models
{
    public class PessoaFisica : Clientes
    {
        public string CPF { get; set; } = "";
        public string RG { get; set; } = "";

        public override string ToString()
        {
            return $"[PF] {base.ToString()} | CPF: {CPF} | RG: {RG}";
        }
    }
}