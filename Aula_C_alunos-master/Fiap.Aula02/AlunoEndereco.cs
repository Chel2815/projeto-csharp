using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace Fiap.Aula02
{
    public class AlunoEndereco : Aluno
    {
        public int idAluno { get; set; }


        [JsonPropertyName("logradouro")]
        public String LogradouroAluno { get; set; }

        [JsonPropertyName("cep")]
        public String CepAluno { get; set; }

        [JsonPropertyName("uf")]
        public String UFAluno { get; set; }

        [JsonPropertyName("estado")]
        public String EstadoAluno { get; set; }


        [JsonPropertyName("bairro")]
        public String BairroAluno { get; set; }



    }
}
