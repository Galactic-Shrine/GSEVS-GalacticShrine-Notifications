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
	 *   [FR] Regroupe les paramètres de template visuel d'une notification.
	 *   [EN] Groups the visual template settings of a notification.
	 * </summary>
	 **/
	public class TemplateNotification {

		/**
		 * <summary>
		 *   [FR] Mode de template à utiliser : couleurs ou images.
		 *   [EN] Template mode to use: colors or images.
		 * </summary>
		 **/
		public ModeTemplateNotification Mode { get; set; } = ModeTemplateNotification.Couleurs;

		/**
		 * <summary>
		 *   [FR] Style visuel à appliquer : plat ou 3D.
		 *   [EN] Visual style to apply: flat or 3D.
		 * </summary>
		 **/
		public StyleNotification Style { get; set; } = StyleNotification.Flat;

		/**
		 * <summary>
		 *   [FR] Couleurs utilisées lorsque le mode est <see cref="ModeTemplateNotification.Couleurs"/>.
		 *   [EN] Colors used when mode is <see cref="ModeTemplateNotification.Couleurs"/>.
		 * </summary>
		 **/
		public TemplateNotificationCouleurs Couleurs { get; set; } = new();

		/**
		 * <summary>
		 *   [FR] Images utilisées lorsque le mode est <see cref="ModeTemplateNotification.Images"/>.
		 *   [EN] Images used when mode is <see cref="ModeTemplateNotification.Images"/>.
		 * </summary>
		 **/
		public TemplateNotificationImages Images { get; set; } = new();

		/**
		 * <summary>
		 *   [FR] Crée une copie indépendante du template.
		 *   [EN] Creates an independent copy of the template.
		 * </summary>
		 **/
		public TemplateNotification Cloner()
			=> new() {
				Mode = Mode,
				Style = Style,
				Couleurs = Couleurs?.Cloner() ?? new TemplateNotificationCouleurs(),
				Images = Images?.Cloner() ?? new TemplateNotificationImages()
			};
	}
}
