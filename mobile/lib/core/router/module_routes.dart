const moduleHomeRoute = {
  'Expenses': 'home',
  'Visits': 'visits',
  'Customers': 'customers',
  'Orders': 'orders',
  'Portfolio': 'portfolio',
  'Surveys': 'surveys',
  'Products': 'products',
};

String resolveInitialRoute(List<String> enabledModules) {
  if (enabledModules.length == 1 && moduleHomeRoute.containsKey(enabledModules.first)) {
    return moduleHomeRoute[enabledModules.first]!;
  }
  return 'field-menu';
}
