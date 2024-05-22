---
title: Modèle d'appli WPF SDI
---

## Principes généraux

Ce modèle met en œuvre une architecture de type VM first, c'est-à-dire qu'on commence par instancier la VM avant de lui associer une vue pour l'afficher dans la zone centrale de la fenêtre principale.

La fenêtre principale est composée d'une zone centrale qui affiche toujours une et une seule vue principale + un pied de page qui peut afficher une vue secondaire partageant la même VM que la vue principale.

La fenêtre principale ne contient aucun menu ni barre d'outil. On navigue entre les écrans via des boutons placés dans les vues. Au démarrage, il faut donc afficher une vue qui contient des boutons pour afficher d'autres écrans.

La vue secondaire peut être utilisée par exemple pour afficher des boutons d'assistant (Précédent, Suivant...) ou un détail de la vue principale. Si elle n'est pas utile, on ne l'instancie pas et elle ne prend donc aucune place à l'écran.

Dans l'application (App.xaml.cs), on crée un fournisseur de service (conteneur IoC) et on y enregistre la fenêtre principale, les vues, la VM de départ et le service de navigation (sous forme de singletons).

Le service de navigation possède :

- Une méthode de navigation qui associe une vue principale et éventuellement une vue secondaire à la vue-modèle souhaitée.
- Un evt pour notifier le changement de vue.

Il est injecté en dépendance dans les constructeurs des VM.

Dans l'application, on s'abonne aux notifications du service de navigation pour afficher la vue principale dans la zone centrale de la fenêtre et la vue secondaire dans le pied de page.

Ce sont les commandes des différentes VM qui instancient les VM et demandent la navigation vers elles au service de navigation.

Toutes les vues implémentent des interfaces spécifiques, qui implémentent elles-mêmes une interface générique IView (vide), de façon à pouvoir remplacer facilement la vue associée à une VM si besoin un jour.

Idem pour les VM. La méthode NavigateTo du service de navigation teste le type d'interface de VM et non le type de classe de VM.

## Gestion des VM

Les VM dérivent toutes d'une classe ViewModelBase qui :

- implémente IViewModel (vide)
- implémente la notification des changements de valeurs de propriétés (`INotifyPropertyChanged`)
- fournit des constructeurs pour recevoir en paramètre le service de navigation (enregistré dans le fournisseur de services) et éventuellement la VM appelante.
- Encapsule le service de navigation en fournissant :
  - une méthode GoBack pour naviguer vers la VM appelante
  - une méthode Navigate qui appelle celle du service de navigation
  - Une méthode virtuelle pure Refresh à redéfinir pour exécuter un traitement au retour d'une VM appelée auparavant.




**Exemple 1** : une VM de liste d'articles (VMList) contient des commandes pour ajouter et modifier un article.

Ces commandes instancient la VM de saisie d'article (VMForm) et demandent la navigation vers la vue correspondante en appelant une méthode Navigate de ViewModelBase, et en lui passant la VM de saisie en paramètre.

Le service de navigation teste le type de VM (son interface), récupère la vue adaptée à la saisie d'article (UCForm) depuis le fournisseur de services IoC, et lève un evt de navigation.

L'application intercepte cet evt et affiche la vue dans la zone centrale de la fenêtre principale.

**Exemple 2** : Après saisie d'un article (qu'on ait validé ou annulé la saisie), on souhaite revenir à l'écran appelant, par exemple la la liste des articles.

- La VM appelante (VMList) passe une référence d'elle-même au constructeur de la VM de saisie d'article (VMForm), sous forme de `IViewModel`.
- Lorsque l'utilisateur demande à fermer la saisie en cliquant sur OK ou Annuler, VMForm demande la navigation vers sa VM appelante en appelant la méthode GoBack de ViewModelBase qui :
  - demande le rafraîchissement de la VM appelante (en exécutant sa méthode Refresh)
  - appelle NavigateTo du service de navigation

- L'appli intercepte la notification du service de navigation et réaffiche la vue correspondante (UCList).

## Echange d'infos entre VM

Chaque saisie gère l'enregistrement des données saisies par l'utilisateur. 

Dans un schéma classique d'une vue de consultation liste et d'une vue de saisie fiche, il faut gérer la mise à jour de la liste au retour de la fiche (ajout et modif), ainsi que l'annulation de la saisie. 2 méthodes possibles pour cela :

**Méthode 1** : relier la ListView à une ObservableCollection avec `IsSynchronizedWithCurrentItem=True` et travailler directement avec l'item courant de la source dans la fiche.

Les valeurs saisies par l'utilisateur sont ainsi envoyées automatiquement à la ListView, même si la classe d'item n'implémente pas INotifyPropertyChanged.

Pour gérer l'ajout d'un nouvel item, il faut ajouter un item vide dans la collection avant l'ouverture de la fiche, et le définir comme item courant. 

Il faut gérer l'annulation en supprimant le nouvel item (cas de l'ajout), ou en restaurant ses valeurs d'origine (cas de la modification). Pour ce dernier cas, il faut implémenter INotifyPropertyChanged sur chaque propriété de l'item (notifier le changement de l'item courant lui-même ne suffit pas).

**Méthode 2** : idem précédente, mais on travaille sur une copie de l'item courant dans la fiche.

La synchro de l'item courant sert alors juste à initialiser les zones de saisie de la fiche, mais ne reflète plus les modifications faites ensuite par l'utilisateur. L'annulation est plus simple à gérer, mais il faut au contraire ajouter ou mettre à jour l'item dans la collection qui alimente la ListView. Cela peut se faire au retour sur la VM de liste, en lui passant en paramètre l'item édité et en utilisant une méthode d'extension UpdateOrAddItem sur ObservableCollection. Pas besoin d'implémenter INotifyPropertyChanged dans ce cas.

:speech_balloon: Le code exemple illustre cette seconde méthode.

NB/ Les VM peuvent se transmettre des infos entre elles :

- de l'appelant à l'appelé : en passant les infos en paramètre du constructeur de l'appelé (ou via une propriété si celle-ci est déclarée sur l'interface)

- de l'appelé à l'appelant : en passant les infos en paramètre de la méthode GoBack. 


## Gestion des vues

### Affichage des vues

Créer des interfaces pour les différents types de vues (ex : IViewListItems, IViewCreateUpdateItem...) de façon à rendre les classes de vues interchangeables.

On implémente les vues sous forme de UserControl.

Dans le gestionnaire de notification de navigation (OnViewNavigating) de l'appli :

- On récupère la vue adaptée à la VM reçue en interrogeant le conteneur IoC
- On affiche cette vue dans la zone centrale de la fenêtre en affectant la propriété Content de cette dernière

### Mise en place du conteneur IoC

Le conteneur IoC de Microsoft (package `Microsoft.Extensions.DependencyInjection`) permet de :

- Instancier les vues à la demande sous forme classique ou de singleton
- Avoir une couche d'abstraction en faisant référence à des interfaces de vues plutôt qu'à des classes de vues dans le reste du code.

Le constructeur de App :

- instancie le conteneur (`ServiceCollection`)
- appelle une méthode dans laquelle on configure les services (`ConfigureServices`)
- construit le fournisseur (`ServiceProvider`).

Dans la méthode ConfigureServices, on enregistre les vues dans le conteneur, en associant interfaces et classes de vues.

### Cas particulier de la fenêtre principale

La fenêtre principale peut être référencée comme les autres vues dans le conteneur IoC. On l'affiche alors dans le gestionnaire `OnStartup ` de l'application et on navigue vers la VM souhaitée pour remplir sa zone centrale.

NB/ Dans App.xaml.cs, j'ai donc enlevé la propriété `StartupUri`.

## Gestion de la fermeture de l'appli

Que faire si l'utilisateur clique sur la croix pour fermer l'appli alors qu'une saisie est en cours ?

**Solution 1** : vérifier qu'au moins une zone a été modifiée dans la saisie, et le cas échéant afficher un message pour demander à l'utilisateur s'il veut enregistrer les modifs en cours.

Pour cela il faut gérer l'evt TextChanged sur chaque zone de texte, l'evt SelectionChanged sur chaque liste déroulante...etc dans chaque écran de saisie. Si les zones de saisie sont nombreuses, ça devient vite fastidieux.

**Solution 2** : à la fermeture de l'appli, si la vue courante est une saisie, afficher un message "Voulez-vous enregistrer le travail en cours ? (O|N|Annuler)", peu importe que l'utilisateur ait réellement commencé à saisir ou non.

**Solution 3**: à la fermeture de l'appli, si la vue courante est une saisie, lancer sa validation sans rien demander. Si la validation échoue, ne pas fermer l'appli.

La solution 2 me semble un bon compromis.

Pour lancer la validation de la saisie en cours à la fermeture de l'appli : 

- Créer une interface IInputViewModel avec une méthode ValidateInput pour la validation de la saisie (renvoie un booléen).
- Implémenter cette interface sur les VM concernées.
- Dans la fenêtre principale, dans le gestionnaire OnClosing, récupérer la vue principale, puis son DataContext. S'il est de type IInputViewModel, appeler sa méthode ValidatInput. Si elle renvoie False, ne pas fermer l'application.



## Autres solutions testées

### Navigation entre VM via une CollectionView

Pour implémenter un mécanisme de navigation simple dans les VM, j'ai tout d'abord conçu l'architecture suivante, qui fonctionne bien, mais qui présente tout de même des inconvénients (cf. + bas) :

- Définir une interface `INavigationService` dérivant de `ICollectionView` (qui permet d'avoir une vue de collection avec la notion d'élément courant et la navigation entre éléments)
- Créer une classe qui implémente cette interface (en mappant ses membres sur ceux de la vue de collection par défaut) et l'instancier dans les ressources de l'appli.
- Dans le constructeur de cette classe, instancier toutes les VM et les stocker dans la collection source
- Injecter une dépendance à ce service dans les VM par constructeur
- Dans la VM principale (associée à la fenêtre principale), définir l'élément courant de la collection de VM du service de navigation comme source du conteneur central de la fenêtre.
- Dans les VM de liste avec de boutons + et Editer qui ouvrent une saisie, appeler la méthode `MoveCurrentToPosition` du service.
- Dans les VM associées à des vues avec boutons OK et Annuler, ces boutons appellent une méthode `MoveCurrentToPrevious` du service

Ce mécanisme permet d'appeler une VM depuis n'importe quelle autre. Cela permet par exemple d'afficher une saisie de catégorie de produits à partir d'une liste de catégories, mais aussi à partir d'une saisie de produit.

Inconvénients:

- Toutes les VM doivent être instanciées dès le départ
- Il faut injecter une dépendance du service de navigation dans les VM
- Il faut que la VM connaisse l'indice de la VM qu'elle veut appeler dans la collection gérée par ce service


### Affichage des vues dans une NavigationWindow

la classe [NavigationWindow](https://docs.microsoft.com/fr-fr/dotnet/api/system.windows.navigation.navigationwindow?view=windowsdesktop-6.0) est un type de fenêtre principale qui peut afficher tout type de vue, mais particulièrement des pages (clase Page). On peut donc implémenter les vues sous forme de pages et les afficher en appelant la méthode Navigate du service de navigation de la fenêtre principale.

L'historique des pages affichées n'a pas d'intérêt ici.

NB/ Le service de navigation n'est accessible qu'à partir d'une fenêtre de type NavigationWindow ou de pages.

**Remarque**

Pour revenir à la VM appelante, au lieu de passer celle-ci en paramètre du constructeur de la VM appelée, on pourrait aussi sans doute utiliser le service de navigation et sa méthode GoBack. On passe la valeur Null en paramètre de l'evt pour indiquer à l'appli de revenir en arrière.

## POC

L'appli exemple contient les éléments suivants :

**Une liste d'articles** qui est l'écran de démarrage. Il contient des boutons d'ajout, modification et suppression d'article, ainsi qu'un bouton pour afficher les paramètres de l'appli.

- Le clic sur "+" ouvre la saisie d'article en mode création.
- Le clic sur Modifier ouvre la saisie d'article en mode modification.

En mode modification, la saisie d'article affiche les valeurs de l'article courant de la liste. L'id de l'article n'est pas éditable.

En mode ajout, les zones de saisies sont vides (ou à 0 pour les valeurs numériques non nullables)

La saisie contient des boutons OK et Annuler qui permettent de revenir à la liste après enregistrement ou non des modifs de l'article.

**Un assistant** qui comprend 2 étapes modélisées par :

- des VM VMStep1 et VMStep2 dérivant de VMWizardStep qui gère en grande partie l'activation des commandes Précédent, Suivant et Annuler
- des vues UCStep1 et UCStep2
- une vue secondaire UCNavigationBar contenant des boutons Précédent, Suivant et Annuler pour branchés sur les commandes de l'étape courante. Elle partage la VM de l'étape courante.

Le bouton Annuler permet de revenir à la liste d'articles. Son libellé est changé en "Terminer" à la dernière étape. 

**Un écran de paramètres** qui contient une zone de texte et un bouton pour ouvrir une boîte de dialogue de sélection de dossier.

## Procédure pour ajouter un nouvel écran

Suivre les étapes suivantes :

1. Créer une interface et une vue, et l'enregistrer dans le fournisseur de services de App.xaml.cs.
2. Créer une interface et une VM dérivée de ViewModelBase.
3. Dans `ViewNavigationService.NavigateTo`, ajouter le code pour récupérer la vue associée à la VM.
4. Dans une des vues existantes, ajouter un bouton pour naviguer vers le nouvel écran.
5. Dans la VM associée à la vue existante, créer la commande associée au bouton et le code pour naviguer vers la VM du nouvel écran.
6. Dans la VM du nouvel écran, gérer le retour à la vue appelante en appelant la méthode GoBack sur une des commandes.

