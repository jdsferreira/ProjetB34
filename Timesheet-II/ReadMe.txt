Ceci est un premier jet du projet Timesheet avec UI.

* * * DO NOT MERGE * * * 

Application WPF .NET 6.0
SE cible : Windows
Cersion du système d'exploitation cible et pris en charge : 7.0
Espace de nom par défaut : Timesheet_II
créé avec Visual Studio 2022

---

Contient :

Main : vide --> se load. Il faut trouver la bonne architecture

Login.xaml
	- page de connexion
	- nom d'utilisateur des employés: son Id. Mot de passe: admin
	- nom d'utilisateur des responsables: admin. Mot de passe: admin

Punchcard.xaml
	- feuille de temps pour saisie par les employés
        - datePicker : il faut trouver une façon de transposer la date pour déterminer s'il s'agit d'un jour ouvrable pour de weekend 
        - liste view montre les jours de la semaine, il va falloir intégrer comment y montrer projet+durée 

Validation.xaml
	- doit-on afficher la timesheet ?
	- ou seulement les messages ?
        - il fait ajouter un bouton quitter 

* NOTE :
	- le listViewDays de l'employé est utilisé 2 fois. Il va falloir penser à ne le créer qu'une seule fois

 - fin -
