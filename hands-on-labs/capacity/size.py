"""Estimate equal-sized zones under the loss of one zone."""
from math import ceil, isfinite
from argparse import ArgumentParser


def per_zone(peak, throughput, zones, factor):
    if zones < 2 or not 0 < factor <= 1:
        raise ValueError("Use at least two zones and a planning factor in (0, 1].")
    if not all(isfinite(value) and value > 0 for value in (peak, throughput)):
        raise ValueError("Rates must be finite and positive.")
    return ceil(peak / (throughput * factor * (zones - 1)))


if __name__ == "__main__":
    parser = ArgumentParser(description=__doc__)
    parser.add_argument("--peak", type=float, default=1620)
    parser.add_argument("--throughput", type=float, default=120)
    parser.add_argument("--zones", type=int, default=3)
    parser.add_argument("--factor", type=float, default=0.7)
    args = parser.parse_args()
    try:
        count = per_zone(**vars(args))
    except ValueError as error:
        parser.error(str(error))
    print(f"{count} per zone, {count * args.zones} total")
