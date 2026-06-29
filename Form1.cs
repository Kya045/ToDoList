using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ToDoList
{
    public partial class Form1 : Form
    {
        // Liste, wo alle Aufgaben gespeichert werden
        List<Aufgabe> meineAufgaben = new List<Aufgabe>();


        public Form1()
        {
            InitializeComponent();

            // Komplette Zeile auswählen
            Tabelle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Auswahl beschränkt auf eine Aufgabe
            Tabelle.MultiSelect = false;

            // Benutzer kann nicht direkt in Tabelle neue Zeilen schreiben
            Tabelle.AllowUserToAddRows = false;

            // Speichern ist am Anfang aus, weil kein Text vorhanden
            KnopfNeu.Enabled = false;
        }




        // Textfeld ist leer -> Speichern Button funktioniert nicht
        // Textfeld ist voll -> Speichern Button funktioniert
        private void TextFeld_TextChanged(object sender, EventArgs e)
        {
            if (TextFeld.Text == "")
            {
                KnopfNeu.Enabled = false;
            }
            else
            {
                KnopfNeu.Enabled = true;
            }
        }




        private void KnopfNeu_Click(object sender, EventArgs e)
        {
            // leere Aufgabe erstellen und Werte/Text aus den Kästchen lesen
            // und in das Aufgaben-Objekt speichern
            // -> Notizen muss leer bleiben, da zuerst noch nichts gespeichert wurde
            Aufgabe neu = new Aufgabe();

            neu.Text = TextFeld.Text;
            neu.Prioritaet = PrioBox.Text;
            neu.Kategorie = KategorieBox.Text;
            neu.Notizen = "";
            neu.Datum = DatumWaehler.Value.ToShortDateString();

            // Aufgabe ist beim Erstellen noch nicht erledigt
            neu.Erledigt = false;

            // wenn alles ausgewählt wurde, wird die Aufgabe in eine Liste geschoben
            // und automatisch nach Priorität sortiert und anzeigt
            meineAufgaben.Add(neu);
            ListeAktualisieren();

            // nachdem eine Aufgabe gespeichert wurde, muss sich die Eingabemöglichkeit
            // zurücksetzen -> wieder leeren
            TextFeld.Text = "";
        }




        // Liste nach Priorität sortieren -> Hoch, Mittel, Niedrig
        // Liste wird aktualisiert und durch neue sortierte Liste ersetzt und verbunden
        // Notizen sind nicht sichtbar, außer eine Aufgabe ist ausgewählt
        private void ListeAktualisieren()
        {
            meineAufgaben = meineAufgaben.OrderBy(a => a.Prioritaet).ToList();

            Tabelle.DataSource = null;
            Tabelle.DataSource = meineAufgaben;

            if (Tabelle.Columns["Notizen"] != null)
                Tabelle.Columns["Notizen"].Visible = false;


            // Anpassung Tabelle (mit Hilfe KI, da es nicht im Design-Fenster funktioniert hat)
            Tabelle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Tabelle.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            foreach (DataGridViewColumn spalte in Tabelle.Columns)
            {
                spalte.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                spalte.HeaderCell.Style.Font = new System.Drawing.Font(Tabelle.Font, System.Drawing.FontStyle.Bold);
                spalte.HeaderCell.Style.BackColor = System.Drawing.Color.White;
                Tabelle.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            }

            if (Tabelle.Columns["Prioritaet"] != null)
                Tabelle.Columns["Prioritaet"].HeaderText = "Priorität";

            if (Tabelle.Columns["Text"] != null)
                Tabelle.Columns["Text"].HeaderText = "Aufgabe";
        }




        // Prüfen ob Aufgabe ausgewählt ist -> wenn nein, dann Fehlermeldung
        // wenn ja, dann Notiz speichern (Nummer der Zeile und checken ob Nummer wirklich in Liste ist)
        // es werden alle Zeilen durchgegangen und dann Notiz mit Aufgabe gemeinsam gespeichert
        // wenn keine Zeile gefunden, dann Fehlermeldung
        private void KnopfNotiz_Click(object sender, EventArgs e)
        {
            if (meineAufgaben.Count == 0)
            {
                MessageBox.Show("Es gibt noch keine Aufgabe!");
                return;
            }

            foreach (DataGridViewRow zeile in Tabelle.Rows)
            {
                if (zeile.Selected == true)
                {
                    int nummer = zeile.Index;

                    if (nummer >= 0 && nummer < meineAufgaben.Count)
                    {
                        meineAufgaben[nummer].Notizen = NotizFeld.Text;
                        MessageBox.Show("Notiz wurde gespeichert!");
                        return;
                    }
                }
            }
            MessageBox.Show("Bitte wähle zuerst eine Aufgabe in der Tabelle aus!");
        }



        // Alle Zeilen werden gecheckt und wenn Zeile ausgewählt ist, wird Zeilennummer gemerkt
        // -> Notiz wird angezeigt
        // Kontrolle, ob das Notizfeld leer ist, dann Abbruch
        // Prüfen ob Zeile ausgewählt wurde und in der Liste existiert, dann anzeigen und stoppen,
        // weil nur diese Zeile benötigt wird
        // wenn nichts gefunden, dann bleibt das Feld leer
        private void Tabelle_SelectionChanged(object sender, EventArgs e)
        {
            if (meineAufgaben.Count == 0)
            {
                NotizFeld.Text = "";
                return;
            }

            foreach (DataGridViewRow zeile in Tabelle.Rows)
            {
                if (zeile.Selected == true)
                {
                    int nummer = zeile.Index;

                    if (nummer >= 0 && nummer < meineAufgaben.Count)
                    {
                        NotizFeld.Text = meineAufgaben[nummer].Notizen;
                        return;
                    }
                }
            }

            NotizFeld.Text = "";
        }



        // Liste leer? -> Nein, Fehlermeldung
        // Alle Zeilen checken und wenn Zeile ausgewählt ist, Zeilennummer merken
        // Prüfen ob Zeile ausgewählt wurde und in der Liste existiert
        // Ausgewählte Zeilennummer löschen -> Aufgabe gelöscht
        // Tabelle aktualisieren und Notizfeld ebenfalls leeren
        // wenn keine Aufgabe ausgewählt -> Fehlermeldung
        private void KnopfLoeschen_Click(object sender, EventArgs e)
        {
            if (meineAufgaben.Count == 0)
            {
                MessageBox.Show("Es gibt keine Aufgabe zum Löschen!");
                return;
            }

            foreach (DataGridViewRow zeile in Tabelle.Rows)
            {
                if (zeile.Selected == true)
                {
                    int nummer = zeile.Index;

                    if (nummer >= 0 && nummer < meineAufgaben.Count)
                    {

                        meineAufgaben.RemoveAt(nummer);
                        ListeAktualisieren();
                        NotizFeld.Text = "";
                        return;
                    }
                }
            }

            MessageBox.Show("Bitte wähle zuerst eine Aufgabe in der Tabelle aus!");
        }



        // Prüfen ob Liste nicht leer ist und wieder Zeilennummer nehmen
        // Alle Zeilen durchgehen und Zeilennummer der ausgewählten Aufgabe merken
        // Prüfen ob Nummer in Liste existiert
        // Aufgabe wird auf erledigt gesetzt und Tabelle aktualisiert
        // wenn nichts ausgewählt -> Fehlermeldung
        private void KnopfErledigt_Click(object sender, EventArgs e)
        {
            if (meineAufgaben.Count == 0)
            {
                MessageBox.Show("Es gibt keine Aufgabe!");
                return;
            }

            foreach (DataGridViewRow zeile in Tabelle.Rows)
            {
                if (zeile.Selected == true)
                {
                    int nummer = zeile.Index;

                    if (nummer >= 0 && nummer < meineAufgaben.Count)
                    {
                        meineAufgaben[nummer].Erledigt = true;
                        ListeAktualisieren();
                        return;
                    }
                }
            }
            MessageBox.Show("Bitte wähle zuerst eine Aufgabe in der Tabelle aus!");
        }



        // Klasse Aufgabe für alle Einzelteile einer Aufgabe (Aufgabe, Priorität, Kategorie, Datum, Notizen)
        public class Aufgabe
        {
            // {get; set;} damit die grafische Tabelle (DataGridView) funktioniert 
            // -> Auslesen, Anzeigen und Hinzufügen neuer Texte 
            public string Text { get; set; }
            public string Prioritaet { get; set; }
            public string Kategorie { get; set; }
            public string Datum { get; set; }
            public string Notizen { get; set; }
            public bool Erledigt { get; set; }
        }
    }
}