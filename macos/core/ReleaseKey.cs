// SPDX-License-Identifier: MPL-2.0
using System.Security.Cryptography;
namespace SupraInstaller {
static class ReleaseKey {
    // Shared Supra Apps SPKI SHA256 4c8c3eda3fa50ed74cb7dc29c59c78cc42fd94910c8d20ea14cc46683012bd18
    internal static RSAParameters Parameters {
        get { return new RSAParameters {
            Exponent=new byte[]{1,0,1},
            Modulus=System.Convert.FromBase64String("xKLgi8EJN2cdqjbxkVm5DFxN0pBNLWSmBvvkcMv9kJA0p+0AJ9R1vFKwNEczDmkIehiJaGISNbv90N60NUHkuq+8iFkaz8Uh42ioJjOukrCAg7eUf+Hdb5MvWeJ8wfXfkbOHZBMcXg7FJJYO/MjRpIhbtn7GJ4tiITWfTcXLyZvOFA1CPEMuKw2J/7JbeXvxj4oa9e7T5wz53WO8BIhf9plm5iMoAjHYH1xZjx7rumAgUNnPc96tWnKtJo6LHZnhPdnqpTM5n4WuvJDBgIOCxQK5Qp+43X0b/R8CcDBTreQyfro0dGNq2Z4qusRnmKMLEtV1cS++W4CsCc67e0wsj1mwq02ybeMIXGeKA6jXVT1B7wgxmjSu/esxIb9hJZXO+UNrpnNys4YUFliTjgHk/Y7U6tvfNUXMUXL2xGrUxo4enGGOEDVu50GX0Ir739t4+hMUhxV572vNzbPhXAs13uC0hdf7qbCT8DHCyjXaiVDvUppeO9d7C1CcyQzlcUEB")
        }; }
    }
}
}
