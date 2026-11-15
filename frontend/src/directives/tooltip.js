import { useTippy } from 'vue-tippy';
import 'tippy.js/dist/tippy.css';
import './tooltip.css';

export default {
    mounted: function (el, binding) {
        const position = binding.arg || 'top';
        const tooltipText = binding.value.content || binding.value;
        const customStyles = binding.value.styles || '';
        const trigger = binding.value.trigger || 'mouseenter focus';

        useTippy(el, {
            content: tooltipText,
            placement: position,
            trigger,
            arrow: true,
            theme: customStyles,
            allowHTML: true,
        })
    },
};
