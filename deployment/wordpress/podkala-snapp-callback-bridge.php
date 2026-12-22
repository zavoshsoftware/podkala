<?php
/**
 * Plugin Name: Podkala SnappPay Callback Bridge
 * Description: Forwards the registered SnappPay callback to the new Podkala checkout.
 *
 * Install on the legacy podkala.com site as
 * wp-content/mu-plugins/podkala-snapp-callback-bridge.php.
 */

defined('ABSPATH') || exit;

function podkala_snapp_redirect_legacy_callback()
{
    if (($_SERVER['REQUEST_METHOD'] ?? '') !== 'POST' ||
        strcasecmp($_SERVER['HTTP_HOST'] ?? '', 'podkala.com') !== 0 ||
        ($_SERVER['REQUEST_URI'] ?? '') !== '/checkout/?wc_status=error&wc_order=17986') {
        return;
    }

    $contentType = explode(';', $_SERVER['CONTENT_TYPE'] ?? '', 2)[0];
    if (strcasecmp(trim($contentType), 'application/x-www-form-urlencoded') !== 0) {
        return;
    }

    $transactionId = $_POST['transactionId'] ?? null;
    $state = $_POST['state'] ?? null;
    $amount = $_POST['amount'] ?? null;
    if (!is_string($transactionId) || !preg_match('/\A[0-9]{1,10}\z/', $transactionId) ||
        !is_string($state) || trim($state) === '' ||
        (strcasecmp($state, 'OK') === 0 &&
            (!is_string($amount) || !preg_match('/\A[0-9]{1,19}\z/', $amount)))) {
        return;
    }

    nocache_headers();
    header('Cache-Control: no-store, private');
    // A 307 keeps SnappPay's original POST and form body.
    if (wp_redirect('https://podkala.com/callback/snapp', 307, 'Podkala SnappPay Bridge')) {
        exit;
    }
}

add_action('init', 'podkala_snapp_redirect_legacy_callback', 0);
