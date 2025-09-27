using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace MauiAppMinhasCompras.Models
{
    public class Produto
    {
        string _descricao;

        [PrimaryKey, AutoIncrement]

        public int Id { get; set; }

        public string Descricao {
            get => _descricao;
            set
            {
                if (value == null)
                {
                    throw new Exception(
                        "Por favor, preencha a descrição");
                }

                _descricao = value;
            }
        }

        public double Quantidade { get; set; }

        public double Preco {  get; set; }

        public double total { get; set; }

    } // Fecha classe
} // Fecha namespace
