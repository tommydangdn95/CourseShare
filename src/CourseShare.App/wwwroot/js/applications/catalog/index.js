var CATALOG_FILTER_FIELDS = ['Keyword', 'CategoryId', 'Level', 'SortOrder'];

let currentCatalogPage = 1;

$(function () {
    readCatalogFilterFromUrl();
    getListCatalog();

    $('#catalogFilter').on('submit', (submitEvent) => {
        submitEvent.preventDefault();
        getListCatalog(1);
    });
    $('#catalogKeyword').on('input', debounce(() => getListCatalog(1), SEARCH_DEBOUNCE_MILLISECONDS));
    $('#catalogFilter select').on('change', () => getListCatalog(1));

    $('#listCatalog').on('click', '[data-page]', function () {
        getListCatalog(Number($(this).data('page')));
        window.scrollTo({ top: 0 });
    });
});

function readCatalogFilterFromUrl() {
    CATALOG_FILTER_FIELDS.forEach((fieldName) => {
        const value = getQueryParameter(fieldName);
        if (value !== null) {
            $('#catalogFilter [name="' + fieldName + '"]').val(value);
        }
    });
    currentCatalogPage = Math.max(1, Number(getQueryParameter('Page')) || 1);
}

function readCatalogFilter() {
    const request = {};
    CATALOG_FILTER_FIELDS.forEach((fieldName) => {
        request[fieldName] = ($('#catalogFilter [name="' + fieldName + '"]').val() || '').trim();
    });
    request.Page = currentCatalogPage;
    return removeEmptyValues(request);
}

function updateCatalogUrl(request) {
    const parameters = new URLSearchParams(request);
    if (currentCatalogPage <= 1) {
        parameters.delete('Page');
    }

    const queryString = parameters.toString();
    window.history.replaceState(null, '', window.location.pathname + (queryString ? '?' + queryString : ''));
}

async function getListCatalog(page) {
    if (page) {
        currentCatalogPage = page;
    }

    const request = readCatalogFilter();
    updateCatalogUrl(request);
    showCatalogSkeleton(true);

    try {
        $('#listCatalog').html(await loadHtml('/course/getlist', request));
    } catch (error) {
        $('#listCatalog').empty();
        notifyError('Không tải được khóa học', getErrorMessage(error));
    } finally {
        showCatalogSkeleton(false);
    }
}

function showCatalogSkeleton(isVisible) {
    $('#listCatalogSkeleton').prop('hidden', !isVisible);
    $('#listCatalog').prop('hidden', isVisible);
}
