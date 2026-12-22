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
	 *   [FR] Résultat retourné après une demande d'affichage de notification.
	 *   [EN] Result returned after a notification display request.
	 * </summary>
	 **/
	public class ResultatNotification {

		/**
		 * <summary>
		 *   [FR] Indique si la demande d'affichage a été acceptée.
		 *   [EN] Indicates whether the display request was accepted.
		 * </summary>
		 **/
		public bool Reussite { get; set; }

		/**
		 * <summary>
		 *   [FR] Message de résultat ou d'erreur.
		 *   [EN] Result or error message.
		 * </summary>
		 **/
		public string? Message { get; set; }

		/**
		 * <summary>
		 *   [FR] Crée un résultat de succès.
		 *   [EN] Creates a success result.
		 * </summary>
		 * <returns>
		 *   [FR] Résultat de succès.
		 *   [EN] Success result.
		 * </returns>
		 **/
		public static ResultatNotification Succes()
			=> new() { Reussite = true };

		/**
		 * <summary>
		 *   [FR] Crée un résultat d'échec.
		 *   [EN] Creates a failure result.
		 * </summary>
		 * <param name="Message">
		 *   [FR] Message décrivant l'échec.
		 *   [EN] Message describing the failure.
		 * </param>
		 * <returns>
		 *   [FR] Résultat d'échec.
		 *   [EN] Failure result.
		 * </returns>
		 **/
		public static ResultatNotification Echec(string Message)
			=> new() { Reussite = false, Message = Message };
	}
}
