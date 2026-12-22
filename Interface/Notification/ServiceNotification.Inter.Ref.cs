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
using GalacticShrine.Notifications;

namespace GalacticShrine.Interface.Notification {

	/**
	 * <summary>
	 *   [FR] Contrat minimal d'un service capable d'afficher des notifications.
	 *   [EN] Minimal contract for a service able to display notifications.
	 * </summary>
	 **/
	public interface ServiceNotificationInterface {

		/**
		 * <summary>
		 *   [FR] Affiche une notification à partir d'un objet d'options.
		 *   [EN] Displays a notification from an options object.
		 * </summary>
		 * <param name="Options">
		 *   [FR] Options d'affichage.
		 *   [EN] Display options.
		 * </param>
		 * <returns>
		 *   [FR] Résultat de la demande d'affichage.
		 *   [EN] Result of the display request.
		 * </returns>
		 **/
		ResultatNotification Afficher(OptionsNotification Options);

		/**
		 * <summary>
		 *   [FR] Affiche une notification simple.
		 *   [EN] Displays a simple notification.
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
		 * <returns>
		 *   [FR] Résultat de la demande d'affichage.
		 *   [EN] Result of the display request.
		 * </returns>
		 **/
		ResultatNotification Afficher(TypeNotification Type, string Titre, string Message);
	}
}
