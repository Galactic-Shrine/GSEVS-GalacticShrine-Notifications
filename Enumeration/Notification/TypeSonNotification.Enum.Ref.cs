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
	 *   [FR] Type de son utilisé par une notification personnalisée.
	 *   [EN] Sound type used by a custom notification.
	 * </summary>
	 **/
	public enum TypeSonNotification {

		/**
		 * <summary>
		 *   [FR] Aucun son.
		 *   [EN] No sound.
		 * </summary>
		 **/
		Aucun,

		/**
		 * <summary>
		 *   [FR] Son choisi automatiquement selon le type logique de notification.
		 *   [EN] Sound automatically selected from the logical notification type.
		 * </summary>
		 **/
		Automatique,

		/**
		 * <summary>
		 *   [FR] Son d'information système.
		 *   [EN] System information sound.
		 * </summary>
		 **/
		Information,

		/**
		 * <summary>
		 *   [FR] Son de succès.
		 *   [EN] Success sound.
		 * </summary>
		 **/
		Succes,

		/**
		 * <summary>
		 *   [FR] Son d'avertissement.
		 *   [EN] Warning sound.
		 * </summary>
		 **/
		Avertissement,

		/**
		 * <summary>
		 *   [FR] Son d'erreur.
		 *   [EN] Error sound.
		 * </summary>
		 **/
		Erreur,

		/**
		 * <summary>
		 *   [FR] Son de question.
		 *   [EN] Question sound.
		 * </summary>
		 **/
		Question,

		/**
		 * <summary>
		 *   [FR] Bip système simple.
		 *   [EN] Simple system beep.
		 * </summary>
		 **/
		Bip,

		/**
		 * <summary>
		 *   [FR] Son personnalisé chargé depuis un fichier WAV.
		 *   [EN] Custom sound loaded from a WAV file.
		 * </summary>
		 **/
		Personnalise
	}
}
