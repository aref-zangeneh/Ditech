'use client'
import React from 'react';
import { MapContainer, TileLayer, Marker, Popup, useMapEvents } from 'react-leaflet';
import L from 'leaflet';
import 'leaflet/dist/leaflet.css';
import clsx from "clsx";

const DefaultIcon = new L.Icon({
    iconUrl: '/images/icon/marker.svg',
    iconSize: [25, 41],
    iconAnchor: [12, 41],
    popupAnchor: [1, -34],
    shadowSize: [41, 41],
});

L.Marker.prototype.options.icon = DefaultIcon;

function ClickHandler({ onClick, viewOnly }) {
    useMapEvents({
        click(e) {
            if (!viewOnly && onClick) {
                onClick({ lat: e.latlng.lat, lng: e.latlng.lng });
            }
        },
    });
    return null;
}

const LeafletMapClient = ({ className, position = { lat: 35.6892, lng: 51.389 }, onMapClick, viewOnly = false }) => {
    return (
        <MapContainer
            center={[position.lat, position.lng]}
            zoom={16}
            scrollWheelZoom={!viewOnly}
            className={clsx('min-h-[140px]', className)}
            style={{ width: '100%', borderRadius: '8px' }}
        >
            <TileLayer
                attribution='&copy; <a href="https://carto.com/">CARTO</a>'
                url='https://{s}.basemaps.cartocdn.com/light_all/{z}/{x}/{y}{r}.png'
            />

            {onMapClick && !viewOnly && <ClickHandler onClick={onMapClick} viewOnly={viewOnly} />}

            <Marker position={[position.lat, position.lng]}>
                <Popup>Location</Popup>
            </Marker>
        </MapContainer>
    );
};

export default LeafletMapClient;
