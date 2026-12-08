// jQuery Validation sayıyı "120.50" biçiminde bekler, bizim sunucu ise
// Türkçe biçimde ("120,50") okuyor. Bu dosya istemci tarafına da
// Türkçe sayı biçimini öğretiyor: 120,50 · 1.250,50 · 99
(function ($) {
    if (!$ || !$.validator) return;

    // nokta binlik ayracı, virgül ondalık ayracı
    var TR = /^-?(?:\d+|\d{1,3}(?:\.\d{3})+)(?:,\d+)?$/;

    function sayiya(metin) {
        return parseFloat(metin.replace(/\./g, '').replace(',', '.'));
    }

    $.validator.methods.number = function (value, element) {
        return this.optional(element) || TR.test(value);
    };

    $.validator.methods.range = function (value, element, param) {
        if (this.optional(element)) return true;
        var n = TR.test(value) ? sayiya(value) : NaN;
        return n >= Number(param[0]) && n <= Number(param[1]);
    };
})(window.jQuery);
