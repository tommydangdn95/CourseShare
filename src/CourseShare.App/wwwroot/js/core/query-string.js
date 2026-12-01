function getQueryParameter(parameterName) {
  const expectedName = parameterName.toLowerCase();
  const parameters = new URLSearchParams(window.location.search);

  for (const [name, value] of parameters) {
    if (name.toLowerCase() === expectedName) {
      return value;
    }
  }

  return null;
}
