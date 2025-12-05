// AJAX Live Search 
$(document).ready(function() {
    let searchTimeout;
    
    // Live Search
    $('#liveSearchInput').on('keyup', function() {
        clearTimeout(searchTimeout);
        const searchTerm = $(this).val();
        
        if (searchTerm.length < 2) {
            $('#searchResults').html('');
            return;
        }
        
        $('#searchResults').html('<div class="text-center p-3"><div class="spinner-border spinner-border-sm" role="status"></div> Searching...</div>');
        
        searchTimeout = setTimeout(function() {
            $.ajax({
                url: '/Events/LiveSearch',
                type: 'GET',
                data: { searchTerm: searchTerm },
                success: function(result) {
                    $('#searchResults').html(result);
                    updateStockIndicators();
                },
                error: function() {
                    $('#searchResults').html('<div class="alert alert-danger">Error loading results</div>');
                }
            });
        }, 300);
    });
    
    // Update Cart Count
    function updateCartCount() {
        $.ajax({
            url: '/Events/GetCartCount',
            type: 'GET',
            success: function(data) {
                const badge = $('#cartCountBadge');
                if (data.count > 0) {
                    badge.text(data.count).show();
                } else {
                    badge.hide();
                }
            }
        });
    }
    
    // Check Stock for Events
    function updateStockIndicators() {
        $('[data-stock-indicator]').each(function() {
            const indicator = $(this);
            const eventId = indicator.data('event-id');
            
            $.ajax({
                url: '/Events/CheckEventStock',
                type: 'GET',
                data: { eventId: eventId },
                success: function(data) {
                    if (data.isSoldOut) {
                        indicator.html('<span class="badge bg-danger">SOLD OUT</span>');
                    } else if (data.isLowStock) {
                        indicator.html('<span class="badge bg-warning text-dark">Only ' + data.available + ' left!</span>');
                    } else {
                        indicator.html('<span class="badge bg-success">' + data.available + ' available</span>');
                    }
                }
            });
        });
    }
    
    // Update cart count on page load
    updateCartCount();
    
    // Update cart count after purchase
    $(document).on('click', '.purchase-btn', function() {
        setTimeout(updateCartCount, 1000);
    });
    
    // Update stock indicators on page load if they exist
    if ($('[data-stock-indicator]').length > 0) {
        updateStockIndicators();
    }
});
