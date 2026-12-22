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

namespace GalacticShrine.Enumeration.Notification {

	/**
	 * <summary>
	 *   [FR] Type logique d'une notification Galactic-Shrine.
	 *   [EN] Logical type of a Galactic-Shrine notification.
	 * </summary>
	 **/
	public enum TypeNotification {

		/**
		 * <summary>
		 *   [FR] Notification d'information générale.
		 *   [EN] General information notification.
		 * </summary>
		 **/
		Information,

		/**
		 * <summary>
		 *   [FR] Notification de succès.
		 *   [EN] Success notification.
		 * </summary>
		 **/
		Succes,

		/**
		 * <summary>
		 *   [FR] Notification d'avertissement.
		 *   [EN] Warning notification.
		 * </summary>
		 **/
		Avertissement,

		/**
		 * <summary>
		 *   [FR] Notification d'erreur.
		 *   [EN] Error notification.
		 * </summary>
		 **/
		Erreur,

		/**
		 * <summary>
		 *   [FR] Notification de question ou de demande d'attention.
		 *   [EN] Question or attention request notification.
		 * </summary>
		 **/
		Question,

		/**
		 * <summary>
		 *   [FR] Notification personnalisée.
		 *   [EN] Custom notification.
		 * </summary>
		 **/
		Personnalise
	}
}
