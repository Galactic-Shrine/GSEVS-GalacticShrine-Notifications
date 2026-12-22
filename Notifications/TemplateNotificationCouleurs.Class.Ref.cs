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

namespace GalacticShrine.Notifications {

	/**
	 * <summary>
	 *   [FR] Définit les couleurs personnalisables d'un template de notification.
	 *   [EN] Defines the customizable colors of a notification template.
	 * </summary>
	 * <remarks>
	 *   [FR] Les couleurs sont stockées sous forme textuelle afin que GalacticShrine.dll reste indépendante de System.Drawing.
	 *   [EN] Colors are stored as text so GalacticShrine.dll remains independent from System.Drawing.
	 * </remarks>
	 **/
	public class TemplateNotificationCouleurs {

		/**
		 * <summary>
		 *   [FR] Couleur du titre.
		 *   [EN] Title color.
		 * </summary>
		 **/
		public string CouleurTitre { get; set; } = "#FFFFFF";

		/**
		 * <summary>
		 *   [FR] Couleur du message.
		 *   [EN] Message color.
		 * </summary>
		 **/
		public string CouleurMessage { get; set; } = "#E2E2EA";

		/**
		 * <summary>
		 *   [FR] Couleur du nom de l'application.
		 *   [EN] Application name color.
		 * </summary>
		 **/
		public string CouleurApplication { get; set; } = "#B2B2BC";

		/**
		 * <summary>
		 *   [FR] Couleur du fond principal.
		 *   [EN] Main background color.
		 * </summary>
		 **/
		public string CouleurArrierePlan { get; set; } = "#1C1C20";

		/**
		 * <summary>
		 *   [FR] Couleur du bloc d'information / image.
		 *   [EN] Information / picture block color.
		 * </summary>
		 **/
		public string CouleurBlocInformation { get; set; } = "#2ECC71";

		/**
		 * <summary>
		 *   [FR] Couleur d'accent utilisée lorsque le template ne force pas une couleur spécifique.
		 *   [EN] Accent color used when the template does not force a specific color.
		 * </summary>
		 **/
		public string? CouleurAccent { get; set; }

		/**
		 * <summary>
		 *   [FR] Couleur de bordure de la notification.
		 *   [EN] Notification border color.
		 * </summary>
		 **/
		public string CouleurBordure { get; set; } = "#464652";

		/**
		 * <summary>
		 *   [FR] Couleur du bouton de fermeture.
		 *   [EN] Close button color.
		 * </summary>
		 **/
		public string CouleurBouton { get; set; } = "#303038";

		/**
		 * <summary>
		 *   [FR] Couleur du texte du bouton de fermeture.
		 *   [EN] Close button text color.
		 * </summary>
		 **/
		public string CouleurBoutonTexte { get; set; } = "#FFFFFF";

		/**
		 * <summary>
		 *   [FR] Couleur de bordure du bouton de fermeture.
		 *   [EN] Close button border color.
		 * </summary>
		 **/
		public string CouleurBoutonBordure { get; set; } = "#4A4A56";

		/**
		 * <summary>
		 *   [FR] Crée une copie indépendante du template de couleurs.
		 *   [EN] Creates an independent copy of the color template.
		 * </summary>
		 **/
		public TemplateNotificationCouleurs Cloner()
			=> new() {
				CouleurTitre = CouleurTitre,
				CouleurMessage = CouleurMessage,
				CouleurApplication = CouleurApplication,
				CouleurArrierePlan = CouleurArrierePlan,
				CouleurBlocInformation = CouleurBlocInformation,
				CouleurAccent = CouleurAccent,
				CouleurBordure = CouleurBordure,
				CouleurBouton = CouleurBouton,
				CouleurBoutonTexte = CouleurBoutonTexte,
				CouleurBoutonBordure = CouleurBoutonBordure
			};
	}
}
