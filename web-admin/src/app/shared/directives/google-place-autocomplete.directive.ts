import { Directive, ElementRef, EventEmitter, OnDestroy, AfterViewInit, Output, inject } from '@angular/core';
import { NgControl } from '@angular/forms';
import { GoogleMapsLoaderService } from '../../core/maps/google-maps-loader.service';
import { environment } from '../../../environments/environment';

export interface PlaceSelectedEvent {
  formattedAddress: string;
  latitude: number;
  longitude: number;
}

@Directive({
  selector: '[appGooglePlaceAutocomplete]',
  standalone: true,
})
export class GooglePlaceAutocompleteDirective implements AfterViewInit, OnDestroy {
  @Output() placeSelected = new EventEmitter<PlaceSelectedEvent>();

  private loader = inject(GoogleMapsLoaderService);
  private el = inject(ElementRef<HTMLInputElement>);
  private ngControl = inject(NgControl, { optional: true, self: true });

  private autocomplete: google.maps.places.Autocomplete | null = null;
  private listener: google.maps.MapsEventListener | null = null;

  readonly apiKeyConfigured = !!environment.googleMapsApiKey;

  async ngAfterViewInit() {
    if (!this.apiKeyConfigured) return;

    try {
      await this.loader.load();
    } catch {
      return;
    }

    if (!google.maps.places) return;

    this.autocomplete = new google.maps.places.Autocomplete(this.el.nativeElement, {
      types: ['address'],
      componentRestrictions: { country: 'co' },
      fields: ['formatted_address', 'geometry'],
    });

    this.listener = this.autocomplete.addListener('place_changed', () => {
      const place = this.autocomplete!.getPlace();
      if (!place.geometry?.location) return;

      const formattedAddress = place.formatted_address ?? this.el.nativeElement.value;
      const latitude = place.geometry.location.lat();
      const longitude = place.geometry.location.lng();

      this.ngControl?.control?.setValue(formattedAddress);
      this.placeSelected.emit({ formattedAddress, latitude, longitude });
    });
  }

  ngOnDestroy() {
    if (this.listener) google.maps.event.removeListener(this.listener);
    if (this.autocomplete) google.maps.event.clearInstanceListeners(this.autocomplete);
  }
}
