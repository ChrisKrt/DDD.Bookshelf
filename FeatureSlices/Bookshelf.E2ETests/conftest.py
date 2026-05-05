"""
pytest configuration for Bookshelf E2E tests.
"""
import pytest


def pytest_addoption(parser):
    """Add custom command-line options for E2E tests."""
    parser.addoption(
        "--api-url",
        action="store",
        default="http://localhost:5000",
        help="Base URL for the Bookshelf API (default: http://localhost:5000)",
    )


@pytest.fixture(scope="session")
def api_base_url(pytestconfig):
    """Base URL for the Bookshelf API. Configurable via --api-url pytest option."""
    return pytestconfig.getoption("--api-url")
