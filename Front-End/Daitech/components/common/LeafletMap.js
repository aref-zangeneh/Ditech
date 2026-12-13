"use client";

import React from "react";
import NeshanMap from "../map/NeshanMap";

/**
 * Backward-compatible wrapper: any legacy import of LeafletMap automatically
 * renders DaiTech's central Neshan Maps Platform component.
 */
export default function LeafletMap({
  viewOnly = false,
  mode,
  ...props
}) {
  return (
    <NeshanMap
      mode={mode || (viewOnly ? "view" : "picker")}
      viewOnly={viewOnly}
      {...props}
    />
  );
}
