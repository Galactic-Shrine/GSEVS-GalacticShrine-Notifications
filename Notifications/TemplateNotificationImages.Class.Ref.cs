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
	 *   [FR] Définit les images personnalisables d'un template de notification.
	 *   [EN] Defines the customizable images of a notification template.
	 * </summary>
	 **/
	public class TemplateNotificationImages {

		/**
		 * <summary>
		 *   [FR] Chemin de l'image utilisée comme fond principal de la notification.
		 *   [EN] Path to the image used as the main notification background.
		 * </summary>
		 **/
		public string? ImageArrierePlan { get; set; }

		/**
		 * <summary>
		 *   [FR] Chemin de l'image utilisée comme fond du bloc information / image.
		 *   [EN] Path to the image used as the information / picture block background.
		 * </summary>
		 **/
		public string? ImageBlocInformation { get; set; }

		/**
		 * <summary>
		 *   [FR] Chemin de l'image utilisée comme pictogramme de notification.
		 *   [EN] Path to the image used as the notification pictogram.
		 * </summary>
		 **/
		public string? ImageIcone { get; set; }

		/**
		 * <summary>
		 *   [FR] Crée une copie indépendante du template d'images.
		 *   [EN] Creates an independent copy of the image template.
		 * </summary>
		 **/
		public TemplateNotificationImages Cloner()
			=> new() {
				ImageArrierePlan = ImageArrierePlan,
				ImageBlocInformation = ImageBlocInformation,
				ImageIcone = ImageIcone
			};
	}
}
