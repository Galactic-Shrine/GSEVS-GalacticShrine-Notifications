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
	 *   [FR] Définit les options sonores d'une notification personnalisée.
	 *   [EN] Defines sound options for a custom notification.
	 * </summary>
	 **/
	public class OptionsSonNotification {

		/**
		 * <summary>
		 *   [FR] Indique si la notification doit émettre un son.
		 *   [EN] Indicates whether the notification should emit a sound.
		 * </summary>
		 **/
		public bool EmettreSon { get; set; } = true;

		/**
		 * <summary>
		 *   [FR] Type de son à jouer.
		 *   [EN] Type of sound to play.
		 * </summary>
		 **/
		public TypeSonNotification Type { get; set; } = TypeSonNotification.Automatique;

		/**
		 * <summary>
		 *   [FR] Chemin du fichier WAV à jouer lorsque le type est <see cref="TypeSonNotification.Personnalise"/>.
		 *   [EN] Path of the WAV file to play when the type is <see cref="TypeSonNotification.Personnalise"/>.
		 * </summary>
		 **/
		public string? CheminFichier { get; set; }

		/**
		 * <summary>
		 *   [FR] Indique si le son personnalisé doit être joué sans bloquer l'interface.
		 *   [EN] Indicates whether the custom sound should be played without blocking the UI.
		 * </summary>
		 **/
		public bool LectureAsynchrone { get; set; } = true;

		/**
		 * <summary>
		 *   [FR] Crée une copie indépendante des options sonores.
		 *   [EN] Creates an independent copy of the sound options.
		 * </summary>
		 **/
		public OptionsSonNotification Cloner()
			=> new() {
				EmettreSon = EmettreSon,
				Type = Type,
				CheminFichier = CheminFichier,
				LectureAsynchrone = LectureAsynchrone
			};
	}
}
