/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 *
 * This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
 * If a copy of the MPL was not distributed with this file, You can obtain one at https://mozilla.org/MPL/2.0/.
 * Modifications to this file must be shared under the same Mozilla Public License, v. 2.0.
 *
 * Cette Forme de Code Source est soumise aux termes de la Licence Publique Mozilla, version 2.0.
 * Si une copie de la MPL ne vous a pas été distribuée avec ce fichier, vous pouvez en obtenir une à l'adresse suivante : https://mozilla.org/MPL/2.0/.
 * Les modifications apportées à ce fichier doivent être partagées sous la même Licence Publique Mozilla, v. 2.0.
 **/

using GalacticShrine.Enumeration.Notification;

namespace GalacticShrine.Notifications {

	/**
	 * <summary>
	 *   [FR] Options communes utilisées pour afficher une notification.
	 *   [EN] Common options used to display a notification.
	 * </summary>
	 * <remarks>
	 *   [FR] Cette classe ne dépend pas d'un framework graphique précis afin de rester utilisable dans GalacticShrine.dll.
	 *   [EN] This class does not depend on a specific UI framework so it can remain usable in GalacticShrine.dll.
	 * </remarks>
	 **/
	public class OptionsNotification {

		/**
		 * <summary>
		 *   [FR] Type logique de la notification.
		 *   [EN] Logical notification type.
		 * </summary>
		 **/
		public TypeNotification Type { get; set; } = TypeNotification.Information;

		/**
		 * <summary>
		 *   [FR] Nom de l'application affiché dans la popup personnalisée.
		 *   [EN] Application name displayed in the custom popup.
		 * </summary>
		 **/
		public string NomApplication { get; set; } = "Galactic-Shrine";

		/**
		 * <summary>
		 *   [FR] Titre de la notification.
		 *   [EN] Notification title.
		 * </summary>
		 **/
		public string Titre { get; set; } = "Notification";

		/**
		 * <summary>
		 *   [FR] Message principal de la notification.
		 *   [EN] Main notification message.
		 * </summary>
		 **/
		public string Message { get; set; } = string.Empty;

		/**
		 * <summary>
		 *   [FR] Texte du bouton de fermeture.
		 *   [EN] Close button text.
		 * </summary>
		 **/
		public string TexteBoutonFermeture { get; set; } = "Fermer";

		/**
		 * <summary>
		 *   [FR] Indique si le bouton de fermeture doit être visible.
		 *   [EN] Indicates whether the close button should be visible.
		 * </summary>
		 **/
		public bool AfficherBoutonFermeture { get; set; } = true;

		/**
		 * <summary>
		 *   [FR] Largeur de la popup en pixels.
		 *   [EN] Popup width in pixels.
		 * </summary>
		 **/
		public int Largeur { get; set; } = 380;

		/**
		 * <summary>
		 *   [FR] Hauteur de la popup en pixels.
		 *   [EN] Popup height in pixels.
		 * </summary>
		 **/
		public int Hauteur { get; set; } = 150;

		/**
		 * <summary>
		 *   [FR] Marge entre la popup et les bords de l'écran de travail.
		 *   [EN] Margin between the popup and the working screen borders.
		 * </summary>
		 **/
		public int Marge { get; set; } = 16;

		/**
		 * <summary>
		 *   [FR] Durée d'affichage automatique en millisecondes.
		 *   [EN] Automatic display duration in milliseconds.
		 * </summary>
		 **/
		public int DureeAffichage { get; set; } = 5000;

		/**
		 * <summary>
		 *   [FR] Indique si la popup se ferme automatiquement.
		 *   [EN] Indicates whether the popup closes automatically.
		 * </summary>
		 **/
		public bool FermerAutomatiquement { get; set; } = true;

		/**
		 * <summary>
		 *   [FR] Indique si la popup doit rester au-dessus des autres fenêtres.
		 *   [EN] Indicates whether the popup should stay above other windows.
		 * </summary>
		 **/
		public bool ToujoursAuDessus { get; set; } = true;

		/**
		 * <summary>
		 *   [FR] Indique si la popup doit apparaître dans la barre des tâches.
		 *   [EN] Indicates whether the popup should appear in the taskbar.
		 * </summary>
		 **/
		public bool AfficherDansBarreDesTaches { get; set; } = false;

		/**
		 * <summary>
		 *   [FR] Position d'affichage de la popup.
		 *   [EN] Popup display position.
		 * </summary>
		 **/
		public PositionNotification Position { get; set; } = PositionNotification.BasDroite;

		/**
		 * <summary>
		 *   [FR] Template visuel utilisé pour dessiner la notification.
		 *   [EN] Visual template used to draw the notification.
		 * </summary>
		 **/
		public TemplateNotification Template { get; set; } = new();

		/**
		 * <summary>
		 *   [FR] Options sonores utilisées par la notification.
		 *   [EN] Sound options used by the notification.
		 * </summary>
		 **/
		public OptionsSonNotification Son { get; set; } = new();

		/**
		 * <summary>
		 *   [FR] Initialise une nouvelle instance de la classe <see cref="OptionsNotification"/>.
		 *   [EN] Initializes a new instance of the <see cref="OptionsNotification"/> class.
		 * </summary>
		 **/
		public OptionsNotification() { }

		/**
		 * <summary>
		 *   [FR] Initialise une nouvelle instance de la classe <see cref="OptionsNotification"/>.
		 *   [EN] Initializes a new instance of the <see cref="OptionsNotification"/> class.
		 * </summary>
		 * <param name="Type">
		 *   [FR] Type logique de la notification.
		 *   [EN] Logical notification type.
		 * </param>
		 * <param name="Titre">
		 *   [FR] Titre de la notification.
		 *   [EN] Notification title.
		 * </param>
		 * <param name="Message">
		 *   [FR] Message principal de la notification.
		 *   [EN] Main notification message.
		 * </param>
		 **/
		public OptionsNotification(TypeNotification Type, string Titre, string Message) {

			this.Type = Type;
			this.Titre = Titre;
			this.Message = Message;
		}

		/**
		 * <summary>
		 *   [FR] Crée une copie indépendante des options actuelles.
		 *   [EN] Creates an independent copy of the current options.
		 * </summary>
		 * <returns>
		 *   [FR] Nouvelle instance contenant les mêmes valeurs.
		 *   [EN] New instance containing the same values.
		 * </returns>
		 **/
		public OptionsNotification Cloner()
			=> new() {
				Type = Type,
				NomApplication = NomApplication,
				Titre = Titre,
				Message = Message,
				TexteBoutonFermeture = TexteBoutonFermeture,
				AfficherBoutonFermeture = AfficherBoutonFermeture,
				Largeur = Largeur,
				Hauteur = Hauteur,
				Marge = Marge,
				DureeAffichage = DureeAffichage,
				FermerAutomatiquement = FermerAutomatiquement,
				ToujoursAuDessus = ToujoursAuDessus,
				AfficherDansBarreDesTaches = AfficherDansBarreDesTaches,
				Position = Position,
				Template = Template?.Cloner() ?? new TemplateNotification(),
				Son = Son?.Cloner() ?? new OptionsSonNotification()
			};
	}
}
