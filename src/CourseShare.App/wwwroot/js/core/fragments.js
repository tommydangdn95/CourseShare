const TOOLTIP_SELECTOR = '[data-bs-toggle="tooltip"]';

function disposeTooltips($container) {
  $container.find(TOOLTIP_SELECTOR).each((index, element) => {
    const tooltip = bootstrap.Tooltip.getInstance(element);
    if (tooltip) {
      tooltip.dispose();
    }
  });
}

function initializeTooltips($container) {
  $container.find(TOOLTIP_SELECTOR).each((index, element) => {
    bootstrap.Tooltip.getOrCreateInstance(element);
  });
}

function renderFragment($container, serverRenderedHtml) {
  disposeTooltips($container);
  $container.html(serverRenderedHtml);
  initializeTooltips($container);
}

async function loadFragment($container, url, queryValues, options) {
  $container.attr('aria-busy', 'true');
  try {
    const serverRenderedHtml = await ajaxHtml(url, queryValues, options);
    renderFragment($container, serverRenderedHtml);
  } finally {
    $container.attr('aria-busy', 'false');
  }
}

function onFragmentAction($container, actionName, handler) {
  const selector = '[data-action="' + actionName + '"]';
  const eventName = actionName.startsWith('change-') ? 'change' : 'click';

  $container.on(eventName, selector, (domEvent) => {
    if (eventName === 'click') {
      domEvent.preventDefault();
    }
    handler($(domEvent.currentTarget), domEvent);
  });
}
