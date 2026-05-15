namespace ControleClientesClientLab.Models
{
    public class Clientes
    {
        public string Nome { get; set; } = "";
        public string Endereco { get; set; } = "";

        // protegidos (# no diagrama)
        protected float valor;
        protected float valor_imposto;
        protected float total;

        public float Valor => valor;
        public float ValorImposto => valor_imposto;
        public float Total => total;

        // Polimorfismo: base virtual
        public virtual void Pagar_Imposto(float v)
        {
            // Exemplo (PF): 10% de imposto
            valor = v;
            valor_imposto = v * 0.10f;
            total = valor + valor_imposto;
        }

        public override string ToString()
        {
            return $"Nome: {Nome} | Endereço: {Endereco} | Valor: {valor:C} | Imposto: {valor_imposto:C} | Total: {total:C}";
        }
    }
}