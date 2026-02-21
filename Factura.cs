using System;
using System.Collections.Generic;
using System.Text;

namespace ControlFacturas_Bran
{
    public class Factura
    {
        // Atributos privados
        private int _numFactura;
        private DateTime _fechaFact;
        private double _montoFact;

        private static double acumulado = 0;
        private static int n = 0;

        // Constructor
        public Factura(int numFactura, DateTime fechaFact, double montoFact)
        {
            this._numFactura = numFactura;
            this._fechaFact = fechaFact;
            this._montoFact = montoFact;

            acumulado += montoFact;
            n++;
        }

        // Propiedades GET
        public int numFactura
        {
            get { return _numFactura; }
        }

        public DateTime fechaFact
        {
            get { return _fechaFact; }
        }

        public double montoFact
        {
            get { return _montoFact; }
        }

        // Métodos
        public int totalFacturas()
        {
            return n;
        }

        public double calculaTotalSubtotal()
        {
            return acumulado;
        }

        public double calculaComision()
        {
            return 0.12 * calculaTotalSubtotal();
        }
    }
}

