using System;

namespace Cadastro_de_Atletas
{
    public class Atleta
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Idade { get; set; }
        public DateTime DataNascimento { get; set; }
        public string Genero { get; set; } // M ou F
        public string Nacionalidade { get; set; }
        public string Modalidade { get; set; }
        public MedicalInfo InformacoesMedicas { get; set; }

        // Construtor da classe Atleta
        public Atleta()
        {
            // Inicializa a propriedade InformacoesMedicas ao criar um novo objeto Atleta
            InformacoesMedicas = new MedicalInfo();
        }
    }
}