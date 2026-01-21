using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tpc_
{
    internal class Salarie
    {
        private int matricule;
        private string nom;
        private string prenom;
        private double salaire;
        private double tauxcs = 0.22 ;

        public int Matricule { get => matricule; set => matricule = value; }
        public string Nom { get => nom; set => nom = value; }
        public string Prenom { get => prenom; set => prenom = value; }
        public double Salaire { get => salaire; set => salaire = value; }
        public double Tauxcs { get => tauxcs; set => tauxcs = value; }

        public Salarie(int pMatricule, string pNom, string pPrenom, double pSalaire, double pTaux) {
            this.matricule = pMatricule;
            this.nom = pNom;
            this.prenom = pPrenom;
            this.salaire = pSalaire;
            this.tauxcs = pTaux;

        
        }

        public Salarie()
        {

        }

        public double calculSalaireNet()
        {
            double salNet = this.Salaire - this.Salaire * this.tauxcs;
            return salNet;
        }


    }
}
