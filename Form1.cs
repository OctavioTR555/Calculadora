namespace Calculadora
{
    public partial class Form1 : Form
    {
        private bool IniciarNuevaEntrada = true;
        //variables para el control
        private string? OperacionPendiente; //? para indicar que puede ser nulo, para evitar errores de referencia nula
        private decimal acumulador; //para almacenar el resultado parcial de las operaciones
        public Form1()
        {
            InitializeComponent();
        }

        public void BotonDigito_Click(object sender, EventArgs args)
        {
            if (sender is not Button boton)//para validaciones de seguridad, para evitar errores
            {
                return;
            }
            AgregarPantalla(boton.Text);
        }

        private void AgregarPantalla(string valor)
        {
            if (IniciarNuevaEntrada)
            {
                txtPantalla.Text = valor == "." ? "0." : valor; //si el valor es un punto, se agrega un cero antes del punto para evitar errores de formato if reducido
                IniciarNuevaEntrada = false;
                return;
            }
            if (valor == "." && txtPantalla.Text.Contains('.', StringComparison.Ordinal))
            {
                return; //evitar agregar un segundo punto decimal
            }
            if (txtPantalla.Text == "0" || txtPantalla.Text == "-0." && valor != ".")
            {
                txtPantalla.Text = txtPantalla.Text.StartsWith("-", StringComparison.Ordinal) ? $"-{valor}" : valor; //reemplazar el cero inicial si se ingresa un dígito diferente a punto

                return;
            }
            txtPantalla.Text += valor; //agregar el dígito al final del texto actual

        }
        private void BotonOperador_Click(object sender, EventArgs args)
        {
            if (sender is not Button boton || boton.Tag is not string operadorSeleccionado)
            {
                return;
            }
            if (!ObtenerValorPantalla(out var valoractual))
            {
                {
                    return; //si no se pudo obtener un valor válido de la pantalla, salir del método
                }

            }
            if (OperacionPendiente is not null && !IniciarNuevaEntrada)
            {
                if (!AplicarOperacionPendiente(valoractual, out decimal resultadoIntermedio))
                {
                    return; //si no se pudo aplicar la operación pendiente, salir del método
                }
                acumulador = resultadoIntermedio; //actualizar el acumulador con el resultado intermedio
                txtPantalla.Text = acumulador.ToString("0.############");
            }
            else
            {
                acumulador = valoractual; //si no hay una operación pendiente, simplemente almacenar el valor actual en el acumulador

            }
            OperacionPendiente = operadorSeleccionado; //actualizar la operación pendiente con el operador seleccionado
            IniciarNuevaEntrada = true; //preparar para la siguiente entrada
            lbl_Operacion.Text = $"{acumulador.ToString("0.############")} {operadorSeleccionado}"; //actualizar la etiqueta de operación para mostrar el acumulador y el operador pendiente
        }

        private bool AplicarOperacionPendiente(decimal valorActual, out decimal resultadoIntermedio)
        {
            resultadoIntermedio = acumulador; //inicializar el resultado intermedio con el valor del acumulador
            switch (OperacionPendiente)
            {
                case "+":
                    resultadoIntermedio = acumulador + valorActual;
                    return true;

                case "-":
                    resultadoIntermedio = acumulador - valorActual;
                    return true;

                case "*":
                    resultadoIntermedio = acumulador * valorActual;
                    return true;

                case "/":
                    if (valorActual == 0)
                    {
                        MessageBox.Show("No se puede dividir entre cero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        //TODO: manejar el error de división por cero de manera más elegante, como restablecer la calculadora o permitir al usuario corregir la entrada
                        return false;
                    }
                    resultadoIntermedio = acumulador / valorActual;
                    return true;
                default: return false;
            }
        }

        private bool ObtenerValorPantalla(out decimal valor)
        {
            return decimal.TryParse(txtPantalla.Text, out valor); //intenta convertir el texto de la pantalla a un decimal, devuelve true si tiene éxito y false si falla);

        }
        private void btnIgual_Click(object sender, EventArgs e)
        {
            if (OperacionPendiente is null || !ObtenerValorPantalla(out var valor))
            {
                return;
            }
            if (IniciarNuevaEntrada)
            {
                valor = acumulador;
            }

            var valorAnterior = acumulador;
            if(!AplicarOperacionPendiente(valor, out var resultado))
            {
                return;
            }
            txtPantalla.Text = FormatearValor(resultado);
            lbl_Operacion.Text = $"{FormatearValor(valorAnterior)} {OperacionPendiente} {FormatearValor(valor)} =";
            acumulador = resultado;
            OperacionPendiente = null;
            IniciarNuevaEntrada = true;
        }
        private static string FormatearValor(decimal valor)
        {
            return valor.ToString("0.############");
        }
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (IniciarNuevaEntrada)
            {
                return;
            }
            if(txtPantalla.Text.Length == 1 || (txtPantalla.Text.Length == 2 && txtPantalla.Text.StartsWith("-")))
            {
                txtPantalla.Text = "0";
                IniciarNuevaEntrada = true;
                return;
            }
            txtPantalla.Text = txtPantalla.Text[..^1];
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            acumulador = 0;
            OperacionPendiente = null;
            txtPantalla.Text = "0";
            lbl_Operacion.Text = "Lista para calcurlar";
        }
        private void btnCambiarSigno_Click(object sender, EventArgs e)
        {
            if (!ObtenerValorPantalla(out var valor) || valor == 0)
            {
                return; 
            }
            valor = -valor;
            txtPantalla.Text = FormatearValor(valor);
        }
    }
}
