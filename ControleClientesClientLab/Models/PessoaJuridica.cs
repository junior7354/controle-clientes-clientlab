namespace ControleClientesClientLab.Models
{
    public class PessoaJuridica : Clientes
    {
        public string CNPJ { get; set; } = "";
        public string IE { get; set; } = "";

        // PJ sobrescreve: imposto diferente (exemplo: 20%)
        public override void Pagar_Imposto(float v)
        {
            valor = v;
            valor_imposto = v * 0.20f;
            total = valor + valor_imposto;
        }

        public override string ToString()
        {
            return $"[PJ] {base.ToString()} | CNPJ: {CNPJ} | IE: {IE}";
        }
    }
}