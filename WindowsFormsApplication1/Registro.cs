using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApplication1
{
    public class Registro
    {
        public int Id { get; set; }
        public int Canal { get; set; }
        public string Operacion { get; set; }
        public string Payload { get; set; }
        public Registro() { }

        public Registro(int id, int canal, string operacion, string payload)
        {
            Id = id;
            Canal = canal;
            Operacion = operacion;
            Payload = payload;
        }

        public override string ToString()
        {
            return string.Format("[{0}] Canal {1} | {2}: {3}", Id, Canal, Operacion, Payload);
        }
    }

}
