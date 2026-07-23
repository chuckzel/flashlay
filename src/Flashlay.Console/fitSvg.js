function fitSvg(svg) {
  const bbox = svg.getBBox();
  svg.setAttribute("viewBox", `${bbox.x} ${bbox.y} ${bbox.width} ${bbox.height}`);
}
fitSvg(document.querySelector("svg"));